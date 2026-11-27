using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using SumaqAgro.Platform.Farming.Application.CommandServices;
using SumaqAgro.Platform.Farming.Application.QueryServices;
using SumaqAgro.Platform.Farming.Domain.Model;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;

namespace SharedIam.Verification;

internal static class FarmingChecks
{
    private static readonly FarmingFixture HttpFixture = new();
    public static readonly GeoCoordinate[] Ring = [new(-12,-77),new(-12,-76.998),new(-11.998,-76.998),new(-11.998,-77)];
    public static void Register(IServiceCollection services)
    {
        services.AddSingleton<IFieldPlotCommandService>(HttpFixture.PlotCommands);
        services.AddSingleton<IFieldPlotQueryService>(HttpFixture.PlotQueries);
        services.AddSingleton<ICropCampaignCommandService>(HttpFixture.CampaignCommands);
        services.AddSingleton<ICropCampaignQueryService>(HttpFixture.CampaignQueries);
        services.AddSingleton<ICampaignLedgerCommandService>(HttpFixture.LedgerCommands);
        services.AddSingleton<ICampaignLedgerQueryService>(HttpFixture.LedgerQueries);
    }
    public static async Task Run(HttpClient http,string token,Action<bool,string> check)
    {
        bool Rejects(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } }
        bool Frozen(Action a) { try { a(); return false; } catch (InvalidOperationException) { return true; } }
        var today = DateOnly.FromDateTime(DateTime.Today);
        check(Rejects(() => _ = new FieldPlot(1,"Plot","Lima",-1)) && Rejects(() => _ = new FieldPlot(1,"Plot","Lima",0,1,null)),
            "plot validates nonnegative area and cooperative/member pairing");
        var polygon = PlotBoundary.Create(Ring);
        check(polygon.Area is >= 1 and <= 3000 && polygon.ToGeoJsonRing()[0].SequenceEqual(polygon.ToGeoJsonRing()[^1]) && polygon.ToGeoJsonRing()[0][0] < -76,
            "polygon computes hectares and closes longitude/latitude GeoJSON ring");
        check(Rejects(() => PlotBoundary.Create([Ring[0],Ring[2],Ring[1],Ring[3]])) &&
              Rejects(() => PlotBoundary.Create([new(0,0),new(0,0.00001),new(0.00001,0.00001)])), "polygon rejects crossed edges and out of range area");
        check(Rejects(() => _ = new SoilBaseline(15,"LOAMY",1,today)) && Rejects(() => _ = new SoilBaseline(7,"LOAMY",1,today.AddDays(1))),
            "soil baseline enforces pH range and rejects future analysis dates");
        check(new SoilBaseline(6.555m,"LOAMY",3.125m,today).Ph == 6.56m, "soil measurements use half up rounding");
        var campaign = new CropCampaign(1,"2026-I","SPECIALTY_COFFEE"," Caturra ",false,null);
        campaign.RecordSowing(today); campaign.Close();
        check(campaign.SeedVariety == "Caturra" && Frozen(() => campaign.SelectCrop("ANDEAN_POTATO")), "finished campaign rejects all subsequent changes");
        check(campaign.DomainEvents.OfType<SumaqAgro.Platform.Farming.Domain.Model.Events.SowingDateRecordedEvent>().Count() == 1,
            "sowing date raises the Farming event for the Crop policy");
        var ledger = new CampaignLedger(1,"SACK");
        ledger.Record("INPUTS","Urea",2,12.555m,today,"offline-1");
        ledger.Record("INPUTS","invalid replay",-1,-1,today,"offline-1");
        check(ledger.Entries.Count == 1 && ledger.TotalInvestment == 25.12m, "offline client sync ID prevents duplicate expense and rounds money before multiplication");
        ledger.Estimate(2,0);
        check(ledger.BreakevenPrice == 12.56m, "zero actual yield falls back to expected yield for breakeven price");
        ledger.Estimate(2,4);
        check(ledger.BreakevenPrice == 6.28m, "positive actual yield takes precedence for breakeven price");
        ledger.Freeze();
        check(Frozen(() => ledger.Record("INPUTS","Urea",1,1,today,"offline-1")) && Frozen(() => ledger.Estimate(10,null)),
            "frozen ledger rejects expense retries and yield updates");

        var f = new FarmingFixture { Limit = null };
        var register = new RegisterFieldPlotCommand(Fixture.AccountId,"Plot","Lima",0);
        var registered = await f.PlotCommands.Handle(register,default);
        check(Equals(registered.Error,FarmingError.PlotPlanRequired) && f.Writes == 0, "plot registration requires a current subscription");
        f.Limit = 1;
        registered = await f.PlotCommands.Handle(register,default);
        check(registered.IsSuccess && f.Commits == 1, "valid plot registration commits under account quota lock");
        registered = await f.PlotCommands.Handle(register,default);
        check(Equals(registered.Error,FarmingError.DuplicatePlot), "duplicate plot name is checked before exhausted quota");
        registered = await f.PlotCommands.Handle(register with { Name = "Other" },default);
        check(Equals(registered.Error,FarmingError.PlotQuotaExceeded), "plot quota comes from subscription instead of hardcoded four");
        f = new FarmingFixture { Limit = 1, ManagesMember = false };
        registered = await f.PlotCommands.Handle(register with { CooperativeId = 2, CooperativeMemberId = 3 },default);
        check(Equals(registered.Error,FarmingError.MemberNotFound), "cooperative plot requires a member managed by the director");
        f.ManagesMember = true;
        registered = await f.PlotCommands.Handle(register with { CooperativeId = 2, CooperativeMemberId = 3 },default);
        check(registered.IsSuccess && registered.Value!.CooperativeMemberId == 3, "cooperative membership is stored with plot");
        registered = await f.PlotCommands.Handle(register with { Name = "Second", CooperativeId = 2, CooperativeMemberId = 4 },default);
        check(Equals(registered.Error,FarmingError.PlotQuotaExceeded), "cooperative quota counts all plots of the cooperative");
        f.PolygonId = null;
        var delineated = await f.PlotCommands.Handle(new DelineateFieldPlotCommand(1,Ring),default);
        check(delineated.IsSuccess && delineated.Value!.Boundary!.Length == 4 && delineated.Value.Status == "WITHOUT_POLYGON", "provider failure preserves committed boundary without active monitoring");
        f.PolygonId = "polygon-new";
        delineated = await f.PlotCommands.Handle(new DelineateFieldPlotCommand(1,Ring),default);
        check(delineated.Value!.AgroMonitoringPolygonId == "polygon-new" && delineated.Value.Status == "ACTIVE_MONITORING", "provider success links polygon through deferred policy");
        await f.PlotCommands.Handle(new DelineateFieldPlotCommand(1,Ring),default);
        check(f.PreviousPolygon == "polygon-new", "redelineation passes old provider polygon for replacement");
        var start = new StartCropCampaignCommand(1,new CropSeason("2026-I"),"SPECIALTY_COFFEE","Caturra",false,today);
        var started = await f.CampaignCommands.Handle(start,default);
        check(started.IsSuccess && f.Ledgers.Count == 1 && f.Ledgers[0].YieldUnit == "SACK", "campaign start opens one coffee ledger after ID assignment");
        started = await f.CampaignCommands.Handle(start,default);
        check(Equals(started.Error,FarmingError.ActiveCampaign), "plot can have only one active campaign");
        var updated = await f.CampaignCommands.Handle(new UpdateCropCampaignCommand(1,null,null,true,null),default);
        check(Equals(updated.Error,FarmingError.InvalidData), "custom seed flag alone is not an update");
        var labor = await f.LedgerCommands.Handle(new RecordDailyLaborExpenseCommand(1,"Aporque",4,2,50,today,"labor-1"),default);
        check(labor.IsSuccess && labor.Value!.TotalInvestment == 400m, "labor expense equals workers times days times daily wage");
        var freight = await f.LedgerCommands.Handle(new RecordFieldFreightExpenseCommand(1,"Chacra - Acopio",150,today,"freight-1"),default);
        check(freight.Value!.TotalInvestment == 550m, "freight adds one unit of transport cost");
        await f.CampaignCommands.Handle(new CloseCropCampaignCommand(1),default);
        check(f.Ledgers[0].Frozen && f.Campaigns[0].Status == "FINISHED", "campaign close policy freezes its ledger");

        http.DefaultRequestHeaders.Authorization = new("Bearer",token);
        var response = await http.PostAsJsonAsync("/api/v1/field-plots",new { ownerUserId = 42, name = "Plot", region = "Lima", areaHectares = 0 });
        check(response.StatusCode == HttpStatusCode.Forbidden, "HTTP plot registration cannot spoof owner");
        response = await http.PostAsJsonAsync("/api/v1/field-plots",new { ownerUserId = Fixture.AccountId, name = "Plot", region = "Lima", areaHectares = 0, cooperativeId = 1, cooperativeMemberId = 1 });
        check(response.StatusCode == HttpStatusCode.Forbidden, "HTTP cooperative registration requires director role");
        HttpFixture.Limit = null;
        response = await http.PostAsJsonAsync("/api/v1/field-plots",new { ownerUserId = Fixture.AccountId, name = "Plot", region = "Lima", areaHectares = 0 });
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.StatusCode == HttpStatusCode.UnprocessableEntity && problem.GetProperty("detail").GetString()!.Contains("suscripción"), "HTTP missing subscription produces localized 422");
        HttpFixture.Limit = 4;
        response = await http.PostAsJsonAsync("/api/v1/field-plots",new { ownerUserId = Fixture.AccountId, name = "Plot", region = "Lima", areaHectares = 0 });
        check(response.StatusCode == HttpStatusCode.Created, "HTTP plot registration succeeds for authenticated owner");
        response = await http.PutAsJsonAsync("/api/v1/field-plots/1/polygon",new { coordinates = Ring.Select(p => new { p.Latitude,p.Longitude }) });
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.StatusCode == HttpStatusCode.OK && json.GetProperty("boundary").GetArrayLength() == 4, "HTTP polygon accepts Spring coordinates payload");
        response = await http.PostAsJsonAsync("/api/v1/crop-campaigns",new { fieldPlotId = 1, season = "2026-I", cropType = "ANDEAN_POTATO", seedVariety = "Yungay", customSeedVariety = false });
        check(response.StatusCode == HttpStatusCode.Created && HttpFixture.Ledgers.Single().YieldUnit == "QUINTAL", "HTTP campaign creates potato ledger with quintal yield unit");
        response = await http.PostAsJsonAsync("/api/v1/campaign-ledgers/1/expenses/inputs",new { inputName = "Urea",quantity = 2,unitPrice = 25,expenseDate = today,clientSyncId = "http-1" });
        json = await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.StatusCode == HttpStatusCode.Created && json.GetProperty("totalInvestment").GetDecimal() == 50m && json.GetProperty("cropCampaignId").GetInt64() == 1, "HTTP expense returns typed Spring ledger resource");
        response = await http.GetAsync("/api/v1/crop-campaigns/1/campaign-ledger");
        check(response.StatusCode == HttpStatusCode.OK, "HTTP ledger can be fetched by campaign relation");
        response = await http.PatchAsJsonAsync("/api/v1/crop-campaigns/1",new { });
        check(response.StatusCode == HttpStatusCode.BadRequest, "HTTP campaign rejects empty PATCH");
        response = await http.PostAsync("/api/v1/crop-campaigns/1/closures",null);
        check(response.StatusCode == HttpStatusCode.OK && HttpFixture.Ledgers[0].Frozen, "HTTP campaign closure freezes cost ledger");
        response = await http.PutAsJsonAsync("/api/v1/campaign-ledgers/1/yield-estimate",new { expectedYield = 10 });
        check(response.StatusCode == HttpStatusCode.Conflict, "HTTP yield update on frozen ledger returns 409");
        response = await http.PutAsJsonAsync("/api/v1/field-plots/1/boundary",new { });
        check(response.StatusCode == HttpStatusCode.NotFound, "legacy boundary route is removed");
        var api = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var operations = api.GetProperty("paths").EnumerateObject().Where(p => new[] { "/api/v1/field-plots", "/api/v1/crop-campaigns", "/api/v1/campaign-ledgers" }.Any(prefix => p.Name.StartsWith(prefix)))
            .Sum(p => p.Value.EnumerateObject().Count(op => new[] { "get","post","put","patch","delete" }.Contains(op.Name)));
        check(operations == 16, "OpenAPI exposes the 16 Spring Farming operations");
        await PolygonMonitoringChecks.Run(check);
    }
}
