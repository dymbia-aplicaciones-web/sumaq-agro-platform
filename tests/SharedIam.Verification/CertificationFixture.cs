using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Certification.Application.Internal.CommandServices;
using SumaqAgro.Platform.Certification.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Certification.Application.Internal.QueryServices;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Events;
using SumaqAgro.Platform.Certification.Domain.Repositories;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SharedIam.Verification;

internal sealed class CertificationFixture
{
    public readonly List<HarvestBatch> Batches=[];
    public readonly List<QualityCertificate> Certificates=[];
    public bool ActiveMember=true,Manages=true,Concurrent;
    public long? Owner=Fixture.AccountId,MemberUser=Fixture.AccountId;
    public IReadOnlyCollection<long> MemberIds=[10];
    public int Writes,OriginReads;
    public IHarvestBatchRepository BatchRepository { get; }
    public IQualityCertificateRepository CertificateRepository { get; }
    public IExternalProfilesService Profiles { get; }
    public IExternalFarmingService Fields { get; }
    public IUnitOfWork Work { get; }
    public HarvestBatchCommandService BatchesService { get; }
    public QualityCertificateCommandService CertificatesService { get; }
    public HarvestCertificationQueryService Queries { get; }
    public CertificationFixture()
    {
        BatchRepository=Stub.For<IHarvestBatchRepository>((method,args) => method.Name switch
        {
            "FindByIdAsync" or "FindByIdAsNoTrackingAsync" => Task.FromResult(Batches.SingleOrDefault(x => x.Id == (long)args![0]!)),
            "AddAsync" => Add(Batches,(HarvestBatch)args![0]!),
            "ExistsByBatchCode" => Task.FromResult(Batches.Any(x => x.BatchCode == (string)args![0]!)),
            "FindByCooperativeId" => Task.FromResult<IEnumerable<HarvestBatch>>(Batches.Where(x => x.CooperativeId == (long)args![0]!).OrderByDescending(x => x.Id).ToArray()),
            "FindByCooperativeIdAndMemberIds" => Task.FromResult<IEnumerable<HarvestBatch>>(Batches.Where(x => x.CooperativeId == (long)args![0]! && ((IReadOnlyCollection<long>)args[1]!).Contains(x.MemberId)).ToArray()),
            _ => throw new NotSupportedException(method.Name)
        });
        CertificateRepository=Stub.For<IQualityCertificateRepository>((method,args) => method.Name switch
        {
            "FindByIdAsync" or "FindByIdAsNoTrackingAsync" => Task.FromResult(Certificates.SingleOrDefault(x => x.Id == (long)args![0]!)),
            "AddAsync" => Add(Certificates,(QualityCertificate)args![0]!),
            "FindByCertificateNumber" => Task.FromResult(Certificates.SingleOrDefault(x => x.CertificateNumber == (string)args![0]!)),
            "FindByHarvestBatchId" => Task.FromResult(Certificates.SingleOrDefault(x => x.HarvestBatchId == (long)args![0]!)),
            "ExistsByCertificateNumber" => Task.FromResult(Certificates.Any(x => x.CertificateNumber == (string)args![0]!)),
            "ExistsByHarvestBatchId" => Task.FromResult(Certificates.Any(x => x.HarvestBatchId == (long)args![0]!)),
            _ => throw new NotSupportedException(method.Name)
        });
        Profiles=Stub.For<IExternalProfilesService>((method,_) => method.Name switch
        {
            "MemberBelongsToCooperative" => Task.FromResult(ActiveMember),
            "ManagesCooperative" => Task.FromResult(Manages),
            "FetchUserIdOfActiveMember" => Task.FromResult(MemberUser),
            "FetchActiveMemberIds" => Task.FromResult(MemberIds),
            _ => throw new NotSupportedException(method.Name)
        });
        Fields=Stub.For<IExternalFarmingService>((method,_) => method.Name switch
        {
            "FetchOwnerUserIdByPlotId" => Task.FromResult(Owner),
            "FindOriginByPlotId" => Origin(),
            _ => throw new NotSupportedException(method.Name)
        });
        Work=Stub.For<IUnitOfWork>((_,_) => Save());
        BatchesService=new(BatchRepository,Profiles,Work,new FixedClock());
        CertificatesService=new(CertificateRepository,BatchRepository,Work,new FixedClock());
        Queries=new(BatchRepository,CertificateRepository,Fields);
    }
    private Task<FieldOrigin?> Origin() { OriginReads++; return Task.FromResult<FieldOrigin?>(new("Parcela","Cajamarca",null)); }
    private static Task Add<T>(List<T> rows,T value)
    {
        typeof(T).GetProperty("Id")!.SetValue(value,(long)rows.Count+1); rows.Add(value); return Task.CompletedTask;
    }
    private async Task Save()
    {
        if(Concurrent) throw new DbUpdateConcurrencyException("simulated race");
        var roots=Batches.Cast<AggregateRoot>().Concat(Certificates).ToArray();
        var events=roots.SelectMany(x => x.DomainEvents).ToArray();
        foreach(var root in roots) root.ClearDomainEvents();
        foreach(var e in events.OfType<BatchGradedEvent>()) await new BatchGradedEventHandler(BatchRepository).Handle(e,default);
        Writes++;
    }
    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026,1,2,3,4,5,TimeSpan.Zero);
    }
}
