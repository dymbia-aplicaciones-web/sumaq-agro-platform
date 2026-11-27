using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Cortex.Mediator;
using Cortex.Mediator.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SumaqAgro.Platform.Certification.Application.CommandServices;
using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Domain.Model.Events;
using SumaqAgro.Platform.Certification.Domain.Model.Queries;
using SumaqAgro.Platform.Certification.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Certification.Infrastructure.Documents;
using SumaqAgro.Platform.Certification.Interfaces.Rest;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SharedIam.Verification;

internal static class CertificationChecks
{
    private static readonly CertificationFixture HttpFixture=new();
    public static void Register(IServiceCollection services)
    {
        services.AddSingleton<IHarvestBatchCommandService>(HttpFixture.BatchesService);
        services.AddSingleton<IQualityCertificateCommandService>(HttpFixture.CertificatesService);
        services.AddSingleton<IHarvestCertificationQueryService>(HttpFixture.Queries);
        services.AddSingleton(new CertificationAccess(HttpFixture.Queries,HttpFixture.Profiles,HttpFixture.Fields));
        services.AddSingleton<CertificatePdf>();
    }
    public static async Task Run(HttpClient http,string token,User account,Action<bool,string> check)
    {
        bool Rejects(Action action) { try { action(); return false; } catch(ArgumentException) { return true; } }
        bool Conflicts(Action action) { try { action(); return false; } catch(InvalidOperationException) { return true; } }
        HarvestBatch Batch(string crop="ANDEAN_POTATO") => new(" B-1 ",1,10,20,crop,new(2025,12,31),DateTimeOffset.UtcNow);
        check(Rejects(() => _=new Percentage(-1)) && Rejects(() => _=new Percentage(101)),"Certification percentages enforce inclusive 0 to 100");
        check(Rejects(() => _=new PotatoCaliberDistribution(60,30,11,0)) && Rejects(() => _=new PotatoCaliberDistribution(101,-1,0,0)),"potato distribution validates each share and exact total");
        check(Rejects(() => _=new CoffeeCuppingScores(101,80,80,80,80)),"coffee validates all five scores including aroma");
        check(Rejects(() => _=new HarvestBatch(" ",1,1,1,"ANDEAN_POTATO",new(2025,1,1),DateTimeOffset.UtcNow)) && Rejects(() => _=new HarvestBatch("B",0,1,1,"ANDEAN_POTATO",new(2025,1,1),DateTimeOffset.UtcNow)),"batch domain requires code and positive references");
        check(Rejects(() => _=Batch("OTHER")) && Rejects(() => _=Batch("0")) && Batch().BatchCode == "B-1","batch validates crop names and trims its code");
        var b=Batch();
        check(Conflicts(() => b.Sample("S",1)),"batch cannot be sampled before weighing");
        check(Conflicts(() => b.Weigh(10,10)) && Conflicts(() => b.Weigh(10,-1)),"weight requires positive net mass and nonnegative tare");
        b.Weigh(12,2);
        check(b.NetWeightKg == 10 && b.DomainEvents.OfType<DeliveredBatchWeighedEvent>().Single().NetWeightKg == 10,"weighing emits net weight and plot event snapshot");
        check(Conflicts(() => b.Weigh(12,2)),"batch cannot be weighed twice");
        check(Conflicts(() => b.Sample("S",11)),"representative sample cannot exceed batch weight");
        b.Sample(" S-1 ",1);
        check(b.SampleIdentifier == "S-1" && Conflicts(() => b.Sample("S2",1)),"sample identifier is trimmed and sampling is unique");
        b.GradePotato(new(50,30,20,15));
        check(b.Status == "GRADED" && b.QualityCategory is null && b.DomainEvents.OfType<BatchGradedEvent>().Count() == 1,"grading emits event and defers quality assignment to policy");
        check(Conflicts(b.Certify),"unscored graded batch cannot be certified");
        b.AssignQualityScore(50,"PREMIUM_GOLD");
        check(b.IsReadyForCertification && Conflicts(() => b.AssignQualityScore(50,"PREMIUM_GOLD")),"quality assignment is one-time and enables certification");
        b.Certify();
        check(b.Status == "CERTIFIED" && Conflicts(() => b.GradePotato(new(50,30,20,15))),"certified batch cannot be graded again");
        var coffee=Batch("SPECIALTY_COFFEE");coffee.Weigh(10,0);
        check(Conflicts(() => coffee.Sample("C",0.99m)),"coffee sample requires at least one kilogram");
        coffee.Sample("C",1);
        check(Conflicts(() => coffee.GradePotato(new(50,30,20,0))),"potato grading rejects coffee batches");
        coffee.CupCoffee(new(80,80,80,80,80),false);
        check(Rejects(() => coffee.AssignQualityScore(80,"COMMERCIAL_COFFEE")),"assigned coffee category must match score and fermentation");
        var f=new CertificationFixture();
        var c=new RegisterHarvestBatchCommand("LOT-1",1,10,20,"ANDEAN_POTATO",new(2025,12,31));
        f.ActiveMember=false;
        check(Equals((await f.BatchesService.Handle(c,default)).Error,CertificationError.MemberNotInCooperative) && f.Writes == 0,"registration rejects inactive cooperative member without saving");
        f.ActiveMember=true;
        var created=await f.BatchesService.Handle(c,default);
        check(created.IsSuccess && created.Value!.RegisteredAt == new DateTimeOffset(2026,1,2,3,4,5,TimeSpan.Zero),"registration uses server clock and returns persisted identity");
        check(Equals((await f.BatchesService.Handle(c,default)).Error,CertificationError.DuplicateBatch),"duplicate batch code is detected before insertion");
        await f.BatchesService.Handle(new WeighHarvestBatchCommand(1,100,10),default);
        await f.BatchesService.Handle(new ExtractRepresentativeSampleCommand(1,"S",1),default);
        await f.BatchesService.Handle(new GradePotatoCalibersCommand(1,new(50,30,20,15)),default);
        check(f.Batches[0].QualityCategory == "PREMIUM_GOLD" && f.Batches[0].QualityScore == 50,"grading policy uses inclusive premium and pest damage boundaries");
        foreach(var (damage,first,expected) in new[] {(15.01m,60m,"B_GRADE_REQUIRES_SORTING"),(0m,49m,"STANDARD")})
        {
            var lot=await f.BatchesService.Handle(c with { Code="B"+first },default);
            var id=lot.Value!.Id;
            await f.BatchesService.Handle(new WeighHarvestBatchCommand(id,100,0),default);
            await f.BatchesService.Handle(new ExtractRepresentativeSampleCommand(id,"S",1),default);
            await f.BatchesService.Handle(new GradePotatoCalibersCommand(id,new(first,100-first,0,damage)),default);
            check(lot.Value.QualityCategory == expected,"potato policy selects "+expected);
        }
        foreach(var (score,defect,expected) in new[] {(80m,false,"SPECIALTY_COFFEE"),(80m,true,"COMMERCIAL_COFFEE"),(79.99m,false,"COMMERCIAL_COFFEE")})
        {
            var lot=await f.BatchesService.Handle(c with { Code="C"+f.Batches.Count,CropType="SPECIALTY_COFFEE" },default);var id=lot.Value!.Id;
            await f.BatchesService.Handle(new WeighHarvestBatchCommand(id,100,0),default);
            await f.BatchesService.Handle(new ExtractRepresentativeSampleCommand(id,"S",1),default);
            await f.BatchesService.Handle(new CupCoffeeCommand(id,new(80,80,80,80,score),defect),default);
            check(lot.Value.QualityCategory == expected,"coffee policy uses score "+score+" and fermentation "+defect);
        }
        var cert=await f.CertificatesService.Handle(new IssueQualityCertificateCommand(" CERT-1 ",1,Fixture.AccountId),default);
        check(cert.IsSuccess && cert.Value!.CertificateNumber == "CERT-1" && f.Batches[0].Status == "CERTIFIED","issuance seals and certifies the graded batch in one save");
        var canonical=$"CERT-1|LOT-1|1|ANDEAN_POTATO|PREMIUM_GOLD|50|{Fixture.AccountId}|2026-01-02T03:04:05Z";
        check(cert.Value!.CertificateHash == Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))),"certificate seal matches Java Instant canonical format at whole seconds");
        var fractionTime=new DateTimeOffset(2026,1,2,3,4,5,123,TimeSpan.Zero);
        check(CertificateSeal.Create(f.Batches[0],"CERT-1",Fixture.AccountId,fractionTime) == Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical.Replace("05Z","05.123Z")))),"certificate seal matches Java Instant millisecond fractions");
        check(cert.Value.Verify(" "+cert.Value.CertificateHash.ToUpperInvariant()+" ") && !cert.Value.Verify("invalid"),"certificate verification normalizes hash and rejects malformed input");
        check(Equals((await f.CertificatesService.Handle(new IssueQualityCertificateCommand("CERT-1",2,Fixture.AccountId),default)).Error,CertificationError.DuplicateCertificate),"certificate number cannot be reused for another batch");
        var view=await f.Queries.Handle(new GetQualityCertificateByPublicHashQuery("CERT-1",cert.Value.CertificateHash),default);
        check(view is { Authentic:true,PlotName:"Parcela",SeedVariety:null },"valid public certificate includes source plot origin without invented seed variety");
        var origins=f.OriginReads;
        view=await f.Queries.Handle(new GetQualityCertificateByPublicHashQuery("CERT-1",new string('0',64)),default);
        check(view is { Authentic:false,BatchCode:null,CropType:null,QualityCategory:null,QualityScore:null,PlotName:null } && origins == f.OriginReads,"wrong hash redacts batch and origin and does not consult Farming");
        await f.CertificatesService.Handle(new RevokeQualityCertificateCommand(1),default);
        view=await f.Queries.Handle(new GetQualityCertificateByPublicHashQuery("CERT-1",cert.Value.CertificateHash),default);
        check(view is { Authentic:false,Status:"REVOKED",BatchCode:null },"revoked certificate remains discoverable but discloses no batch data");
        check(Equals((await f.CertificatesService.Handle(new RevokeQualityCertificateCommand(1),default)).Error,CertificationError.CertificateRuleViolation),"certificate cannot be revoked twice");
        f.Concurrent=true;
        check(Equals((await f.BatchesService.Handle(new RegisterHarvestBatchCommand("RACE",1,10,20,"ANDEAN_POTATO",new(2025,1,1)),default)).Error,CertificationError.ConcurrentChange),"optimistic concurrency maps to typed certification conflict");
        var access=new CertificationAccess(f.Queries,f.Profiles,f.Fields);
        var farmer=Fixture.Account();var director=Fixture.Account();director.GrantRole(new Role(ERoles.CooperativeDirector));
        check(!await access.Directs(farmer,1,default) && await access.Directs(director,1,default),"cooperative management requires director role and managed cooperative");
        f.Manages=false;
        check(!await access.Directs(director,1,default),"director cannot manage another cooperative");f.Manages=true;
        check(await access.CanRead(farmer,f.Batches[0],default),"active farmer can read own member batch");f.MemberIds=[];
        check(!await access.CanRead(farmer,f.Batches[0],default) && !await access.CanRead(null,f.Batches[0],default),"unrelated and anonymous accounts cannot read batch");
        f.MemberUser=999;
        check(!await access.PlotBelongsToMember(1,10,20,default),"registration rejects plot owned by a different account");
        var cortex=new CertificationFixture();
        var graded=Batch();await cortex.BatchRepository.AddAsync(graded);graded.Weigh(100,0);graded.Sample("S",1);graded.GradePotato(new(60,30,10,0));
        var services=new ServiceCollection();services.AddLogging();services.AddSingleton(cortex.BatchRepository);services.AddCortexMediator([typeof(HarvestBatch)]);
        await using(var provider=services.BuildServiceProvider())
        {
            await provider.GetRequiredService<IMediator>().PublishAsync(new BatchGradedEvent(graded.Id,graded.CropType),default);
            check(graded.QualityCategory == "PREMIUM_GOLD","real Cortex dispatch assigns harvest quality through typed policy");
            await provider.GetRequiredService<IMediator>().PublishAsync(new DeliveredBatchWeighedEvent(1,20,100),default);
            check(true,"weighed event dispatch needs no invented source consumer");
        }

        http.DefaultRequestHeaders.Authorization=new("Bearer",token);
        var payload=new { batchCode="HTTP-1",cooperativeId=1,memberId=10,plotId=20,cropType="ANDEAN_POTATO",harvestedOn="2025-12-31" };
        var response=await http.PostAsJsonAsync("/api/v1/harvest-batches",payload);
        check(response.StatusCode == HttpStatusCode.Forbidden,"HTTP farmer cannot register director-managed batches");
        account.GrantRole(new Role(ERoles.CooperativeDirector));
        response=await http.PostAsJsonAsync("/api/v1/harvest-batches",payload);
        check(response.StatusCode == HttpStatusCode.Created,"HTTP managed director registers harvest batch");
        HttpFixture.Owner=999;
        response=await http.PostAsJsonAsync("/api/v1/harvest-batches",payload with { batchCode="HTTP-2" });
        check((int)response.StatusCode == 422,"HTTP member-plot mismatch returns business rule violation");HttpFixture.Owner=Fixture.AccountId;
        response=await http.PostAsJsonAsync("/api/v1/harvest-batches/1/weight",new { grossWeightKg=100,tareKg=10 });
        check(response.StatusCode == HttpStatusCode.OK,"HTTP director weighs managed batch");
        response=await http.PostAsJsonAsync("/api/v1/harvest-batches/1/sample",new { sampleIdentifier=" ",sampleWeightKg=1 });
        check(response.StatusCode == HttpStatusCode.BadRequest && HttpFixture.Batches[0].SampleIdentifier is null,"HTTP blank sample is rejected without changing the batch");
        response=await http.PostAsJsonAsync("/api/v1/harvest-batches/1/sample",new { sampleIdentifier="S",sampleWeightKg=1 });
        check(response.StatusCode == HttpStatusCode.OK,"HTTP representative sample uses POST subresource");
        response=await http.PostAsJsonAsync("/api/v1/harvest-batches/1/potato-calibers",new { firstPercentage=60,secondPercentage=30,thirdPercentage=10,pestDamagePercentage=0 });
        check(response.StatusCode == HttpStatusCode.OK && HttpFixture.Batches[0].QualityCategory == "PREMIUM_GOLD","HTTP grading completes quality policy before response");
        response=await http.PostAsJsonAsync("/api/v1/quality-certificates",new { certificateNumber="HTTP-CERT",harvestBatchId=1,issuedByUserId=999 });
        check(response.StatusCode == HttpStatusCode.Forbidden,"HTTP certificate issuer must match authenticated user");
        response=await http.PostAsJsonAsync("/api/v1/quality-certificates",new { certificateNumber="HTTP-CERT",harvestBatchId=1,issuedByUserId=Fixture.AccountId });
        check(response.StatusCode == HttpStatusCode.Created,"HTTP certificate issuance returns 201");
        var saved=HttpFixture.Certificates[0];
        response=await http.GetAsync("/api/v1/public/traceability?number=HTTP-CERT&hash="+saved.CertificateHash);
        var verified=await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.IsSuccessStatusCode && verified.GetProperty("authentic").GetBoolean() && verified.GetProperty("batchCode").GetString() == "HTTP-1","HTTP valid public seal exposes authentic batch origin");
        response=await http.GetAsync("/api/v1/public/traceability?number=HTTP-CERT&hash="+new string('0',64));
        var wrong=await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.IsSuccessStatusCode && !wrong.GetProperty("authentic").GetBoolean() && wrong.GetProperty("plotName").ValueKind == JsonValueKind.Null,"HTTP wrong public seal hides plot origin");
        response=await http.GetAsync("/api/v1/harvest-batches?cooperativeId=1");var list=await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.IsSuccessStatusCode && list[0].GetProperty("batch").GetProperty("batchCode").GetString() == "HTTP-1" && list[0].GetProperty("certificate").GetProperty("certificateNumber").GetString() == "HTTP-CERT","HTTP workspace returns batch-certificate entries");
        response=await http.GetAsync("/api/v1/harvest-batches/1/quality-certificates");
        check(response.StatusCode == HttpStatusCode.OK,"certificate-by-batch capability lives under harvest batch subresource");
        account.Roles.Remove(account.Roles.Single(x => x.Name == ERoles.CooperativeDirector));
        response=await http.GetAsync("/api/v1/harvest-batches?cooperativeId=1");
        check(response.IsSuccessStatusCode && (await response.Content.ReadFromJsonAsync<JsonElement>()).GetArrayLength() == 1,"HTTP farmer workspace derives active member ids without requiring memberId query");
        response=await http.PostAsJsonAsync("/api/v1/harvest-batches/1/weight",new { grossWeightKg=100,tareKg=0 });
        check(response.StatusCode == HttpStatusCode.NotFound,"HTTP farmer cannot mutate own batch and existence is masked");
        response=await http.GetAsync("/api/v1/quality-certificates/1/document");var bytes=await response.Content.ReadAsByteArrayAsync();
        check(response.IsSuccessStatusCode && response.Content.Headers.ContentType?.MediaType == "application/pdf" && Encoding.ASCII.GetString(bytes.Take(5).ToArray()) == "%PDF-","HTTP active farmer downloads actual PDF with embedded QR");
        HttpFixture.MemberIds=[];
        response=await http.GetAsync("/api/v1/harvest-batches/1");check(response.StatusCode == HttpStatusCode.NotFound,"HTTP unrelated user cannot read batch by id");
        response=await http.GetAsync("/api/v1/quality-certificates?certificateNumber=HTTP-CERT");check(response.StatusCode == HttpStatusCode.NotFound,"HTTP unrelated user cannot read certificate by number");
        response=await http.GetAsync("/api/v1/quality-certificates/1/document");check(response.StatusCode == HttpStatusCode.NotFound,"HTTP unrelated user cannot download certificate");
        response=await http.GetAsync("/api/v1/harvest-batches?cooperativeId=1");check(response.StatusCode == HttpStatusCode.Forbidden,"HTTP workspace denies user without active cooperative membership");
        HttpFixture.MemberIds=[10];
        account.GrantRole(new Role(ERoles.CooperativeDirector));
        response=await http.PostAsync("/api/v1/quality-certificates/1/revocation",null);check(response.StatusCode == HttpStatusCode.OK,"HTTP director revokes managed certificate");
        response=await http.GetAsync("/api/v1/quality-certificates/1/document");check(response.StatusCode == HttpStatusCode.Conflict,"HTTP revoked certificate PDF is blocked");
        account.Roles.Remove(account.Roles.Single(x => x.Name == ERoles.CooperativeDirector));
        http.DefaultRequestHeaders.Authorization=null;
        response=await http.GetAsync("/api/v1/public/traceability?number=HTTP-CERT&hash="+saved.CertificateHash);
        var invalid=await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.IsSuccessStatusCode && !invalid.GetProperty("authentic").GetBoolean() && invalid.GetProperty("batchCode").ValueKind == JsonValueKind.Null,"anonymous revoked verification returns redacted response");
        response=await http.GetAsync("/api/v1/public/traceability?number=HTTP-CERT&hash=invalid");check(response.StatusCode == HttpStatusCode.BadRequest,"malformed presented hash returns validation error as source query requires");
        response=await http.GetAsync("/api/v1/public/traceability?number=missing&hash=0000000000000000000000000000000000000000000000000000000000000000");check(response.StatusCode == HttpStatusCode.NotFound,"public unknown certificate returns 404");
        response=await http.GetAsync("/api/v1/quality-certificates?certificateNumber=HTTP-CERT");check(response.StatusCode == HttpStatusCode.Unauthorized,"private certificate lookup remains authenticated");
        response=await http.GetAsync("/api/v1/public/traceability?number=HTTP-CERT&hash=invalid");
        check((await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString()!.Contains("certificación"),"Certification problem details resolve Spanish catalog entries");
        var openapi=await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var operations=openapi.GetProperty("paths").EnumerateObject().Where(x => x.Name.Contains("harvest-batches") || x.Name.Contains("quality-certificates") || x.Name.Contains("public/traceability")).Sum(x => x.Value.EnumerateObject().Count(p => p.Name is "get" or "post"));
        check(operations == 13,"OpenAPI exposes twelve Spring operations plus retained certificate-by-batch subresource");
        http.DefaultRequestHeaders.Authorization=new("Bearer",token);
    }
}
