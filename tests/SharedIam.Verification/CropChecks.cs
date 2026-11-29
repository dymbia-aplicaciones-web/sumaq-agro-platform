using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Cortex.Mediator;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
using Cortex.Mediator.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Application.QueryServices;
using SumaqAgro.Platform.Crop.Application.Internal.QueryServices;
using SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Crop.Application.Internal.Background;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Crop.Infrastructure.Background;
using SumaqAgro.Platform.Farming.Domain.Model.Events;

namespace SharedIam.Verification;

internal static class CropChecks
{
    private static readonly CropFixture HttpFixture=new();
    public static void Register(IServiceCollection services)
    {
        services.AddSingleton<IPestReportCommandService>(HttpFixture.ReportCommands);
        services.AddSingleton<IFieldInspectionCommandService>(HttpFixture.InspectionCommands);
        services.AddSingleton<ITechnicalPrescriptionCommandService>(HttpFixture.PrescriptionCommands);
        services.AddSingleton<IRegionalBulletinCommandService>(HttpFixture.BulletinCommands);
        services.AddSingleton<ISatelliteObservationCommandService>(HttpFixture.ObservationCommands);
        services.AddSingleton<IClimateForecastCommandService>(HttpFixture.ForecastCommands);
        services.AddSingleton<IAgroclimaticAlertCommandService>(HttpFixture.AlertCommands);
        services.AddSingleton<IPestReportQueryService>(new PestReportQueryService(HttpFixture.ReportRepository));
        services.AddSingleton<IFieldInspectionQueryService>(new FieldInspectionQueryService(HttpFixture.InspectionRepository));
        services.AddSingleton<ITechnicalPrescriptionQueryService>(new TechnicalPrescriptionQueryService(HttpFixture.PrescriptionRepository));
        services.AddSingleton<IRegionalBulletinQueryService>(new RegionalBulletinQueryService(HttpFixture.BulletinRepository));
        var raster = Stub.For<ISatelliteRaster>((method, _) => method.Name switch
        {
            "FindIndices" => Task.FromResult<IReadOnlyCollection<string>>(["NDVI", "NDWI"]),
            "ReadTile" => Task.FromResult<byte[]?>([137, 80, 78, 71, 13, 10, 26, 10]),
            _ => throw new NotSupportedException(method.Name)
        });
        var access = Stub.For<IProducerPlotAccess>((_, _) => Task.FromResult(false));
        services.AddSingleton<ISatelliteRasterQueryService>(
            new SatelliteRasterQueryService(HttpFixture.ObservationRepository, HttpFixture.Farming, access, raster));
        services.AddSingleton<ISatelliteObservationQueryService>(new SatelliteObservationQueryService(HttpFixture.ObservationRepository));
        services.AddSingleton<IClimateForecastQueryService>(new ClimateForecastQueryService(HttpFixture.ForecastRepository));
        services.AddSingleton<IAgroclimaticAlertQueryService>(new AgroclimaticAlertQueryService(HttpFixture.AlertRepository));
    }
    public static async Task Run(HttpClient http,string token,Action<bool,string> check)
    {
        bool Rejects(Action a) { try { a(); return false; } catch(ArgumentException) { return true; } }
        bool Conflicts(Action a) { try { a(); return false; } catch(InvalidOperationException) { return true; } }
        check(Rejects(() => _=new NdviIndex(double.NaN)) && Rejects(() => _=new NdwiIndex(1.01)) && Rejects(() => _=new Percentage(101)),
            "Crop indices and percentages reject nonfinite or out of range values");
        check(Rejects(() => _=new SatelliteObservation(1,DateTimeOffset.UtcNow,"S2",null,null,10,null)),
            "satellite observation requires at least one vegetation index");
        var captureEvent=new SatelliteObservation(1,DateTimeOffset.UtcNow,"S2",0.5,0.2,10,290).DomainEvents.OfType<SatelliteObservationRecordedEvent>().Single();
        var forecastEvent=new ClimateForecast("Lima",20,50,DateTimeOffset.UtcNow,"Source").DomainEvents.OfType<ClimateForecastRecordedEvent>().Single();
        check(captureEvent.NdviMean!.Value == 0.5 && captureEvent.CloudCoveragePercent.Value == 10 && captureEvent.SurfaceTempKelvin == 290 && forecastEvent.TemperatureCelsius == 20 && forecastEvent.RainChance.Value == 50,
            "Crop events preserve complete observation and forecast snapshots");
        var report=new PestReport(1,2,"  Hojas amarillas y puntos  ","HIGH");
        check(report.Description == "Hojas amarillas y puntos" && Conflicts(report.Resolve), "report trims text and cannot resolve while pending");
        report.MarkInspected(); report.Resolve();
        check(report.Status == "RESOLVED" && Conflicts(report.MarkInspected), "report transitions pending to inspected to resolved");
        var f=new CropFixture();
        var recorded=await f.ReportCommands.Handle(new RecordPestReportCommand(1,Fixture.AccountId,"Hojas amarillas y puntos","HIGH"),default);
        var schedule=new ScheduleFieldInspectionCommand(recorded.Value!.Id,9,f.Clock.Now.AddHours(1));
        var inspection=await f.InspectionCommands.Handle(schedule with { ScheduledAt=f.Clock.Now },default);
        check(Equals(inspection.Error,CropError.InvalidData), "inspection must be scheduled strictly after current time");
        inspection=await f.InspectionCommands.Handle(schedule,default);
        check(inspection.IsSuccess && inspection.Value!.PlotId == 1, "inspection obtains plot from pending pest report");
        var duplicate=await f.InspectionCommands.Handle(schedule,default);
        check(Equals(duplicate.Error,CropError.DuplicateInspection), "report permits only one inspection");
        var complete=await f.InspectionCommands.Handle(new CompleteFieldInspectionCommand(1,"Hallazgos suficientes"),default);
        check(Equals(complete.Error,CropError.InspectionCannotComplete), "inspection cannot complete before scheduled time");
        f.Clock.Now=schedule.ScheduledAt;
        complete=await f.InspectionCommands.Handle(new CompleteFieldInspectionCommand(1,"  Hallazgos suficientes  "),default);
        check(complete.IsSuccess && complete.Value!.Findings == "Hallazgos suficientes" && f.Reports[0].Status == "INSPECTED",
            "completed inspection policy marks its report inspected within the outer save");
        complete=await f.InspectionCommands.Handle(new CompleteFieldInspectionCommand(1,"Hallazgos suficientes"),default);
        check(Equals(complete.Error,CropError.InspectionCannotComplete), "completed inspection cannot complete twice");
        var day=new DateOnly(2026,1,1);
        var issue=new IssueTechnicalPrescriptionCommand(1,9," Product "," Dose "," Instructions ",day);
        var prescription=await f.PrescriptionCommands.Handle(issue with { ApplicationDate=day.AddDays(-1) },default);
        check(Equals(prescription.Error,CropError.InvalidData), "prescription application date cannot precede Lima today");
        prescription=await f.PrescriptionCommands.Handle(issue,default);
        check(prescription.IsSuccess && prescription.Value!.Product == "Product", "prescription accepts Lima today and trims its text");
        prescription=await f.PrescriptionCommands.Handle(issue,default);
        check(Equals(prescription.Error,CropError.DuplicatePrescription), "report permits only one prescription");
        prescription=await f.PrescriptionCommands.Handle(new RegisterTechnicalPrescriptionApplicationCommand(1),default);
        check(prescription.IsSuccess && prescription.Value!.Status == "APPLIED" && prescription.Value.AppliedAt is not null,
            "application confirmation records applied status and timestamp");
        prescription=await f.PrescriptionCommands.Handle(new RegisterTechnicalPrescriptionApplicationCommand(1),default);
        check(Equals(prescription.Error,CropError.PrescriptionAlreadyApplied), "prescription application cannot be registered twice");
        var bulletin=await f.BulletinCommands.Handle(new PublishRegionalBulletinCommand(9," Lima "," Bulletin ",null),default);
        check(bulletin.IsSuccess && bulletin.Value!.Content is null && bulletin.Value.Region == "Lima", "bulletin allows null content as in Spring");

        f=new CropFixture { Owner=42 };
        var import=new ImportSatelliteObservationCommand(1,Fixture.AccountId,f.Clock.Now.AddDays(-5),f.Clock.Now);
        var observation=await f.ObservationCommands.Handle(import,default);
        check(Equals(observation.Error,CropError.FieldPlotNotFound) && f.ImageryCalls == 0, "satellite import hides plots owned by another account");
        f.Owner=Fixture.AccountId; f.Polygon="";
        observation=await f.ObservationCommands.Handle(import,default);
        check(Equals(observation.Error,CropError.MonitoringPolygonRequired), "satellite import requires linked polygon");
        f.Polygon="polygon-1";
        observation=await f.ObservationCommands.Handle(import with { Start=f.Clock.Now.AddMilliseconds(1), End=f.Clock.Now.AddMilliseconds(2) },default);
        check(Equals(observation.Error,CropError.InvalidData), "satellite range must advance at whole second precision");
        f.Observations.Clear(); f.ImageryCalls=0;
        observation=await f.ObservationCommands.Handle(import,default);
        var savedId=observation.Value!.Id;
        observation=await f.ObservationCommands.Handle(import,default);
        check(observation.IsSuccess && observation.Value!.Id == savedId && f.Observations.Count == 1, "repeated satellite import reuses existing capture");
        var partialFixture = new CropFixture();
        partialFixture.Captures = call => new SatelliteMeasurement(partialFixture.Clock.Now.AddDays(-1).ToUnixTimeSeconds(),
            "S2", call == 1 ? 0.5 : 0.4, call == 1 ? null : 0, 10);
        var partial = await partialFixture.ObservationCommands.Handle(import, default);
        var completed = await partialFixture.ObservationCommands.Handle(import, default);
        check(partial.IsSuccess && completed.IsSuccess && completed.Value!.Id == partial.Value!.Id &&
              completed.Value.NdviMean == 0.5 && completed.Value.NdwiMean == 0 && partialFixture.Observations.Count == 1,
            "reimport completes a partial capture in place, keeps existing values and accepts zero");
        f.Captures=_ => { f.Polygon="changed"; return new SatelliteMeasurement(f.Clock.Now.ToUnixTimeSeconds(),"S2",0.4,0.2,10); };
        observation=await f.ObservationCommands.Handle(import,default);
        check(Equals(observation.Error,CropError.MonitoringPolygonChanged), "satellite import rejects a polygon changed during provider lookup");
        f=new CropFixture();
        f.Captures=call => new SatelliteMeasurement(f.Clock.Now.AddDays(-call*365+1).ToUnixTimeSeconds(),"S2",0.5,call == 1 ? null : 0.2,10);
        observation=await f.ObservationCommands.Handle(new RequestSatelliteObservationImportCommand(1,Fixture.AccountId),default);
        check(observation.IsSuccess && observation.Value!.NdwiMean is not null && f.ImageryCalls == 2, "archive search prefers an older complete capture over newest partial capture");
        f=new CropFixture();
        f.Captures=call => call == 1 ? new SatelliteMeasurement(f.Clock.Now.AddDays(-1).ToUnixTimeSeconds(),"S2",0.5,null,10) : null;
        observation=await f.ObservationCommands.Handle(new RequestSatelliteObservationImportCommand(1,Fixture.AccountId),default);
        check(observation.IsSuccess && observation.Value!.NdwiMean is null && f.ImageryCalls > 1, "archive search falls back to latest partial capture after exhausting windows");
        f=new CropFixture { ProviderFails=true };
        observation=await f.ObservationCommands.Handle(import,default);
        check(Equals(observation.Error,CropError.ProviderUnavailable) && f.Observations.Count == 0, "satellite provider failure creates no observation");

        f=new CropFixture();
        f.WeatherPoints=[new(new DateTimeOffset(2026,1,1,5,0,0,TimeSpan.Zero),-4,0), new(new DateTimeOffset(2026,1,1,8,0,0,TimeSpan.Zero),35,0)];
        var forecast=await f.ForecastCommands.Handle(new ImportClimateForecastCommand(1,Fixture.AccountId),default);
        check(forecast.IsSuccess && forecast.Value!.Count == 1 && forecast.Value[0].ForecastDate.Hour == 5 && forecast.Value[0].TemperatureCelsius == 15.5,
            "weather import aggregates daily temperature at Lima midnight");
        check(f.Alerts.Count == 2 && f.Alerts.Any(a => a.Severity == "CRITICAL" && a.Title == "Riesgo de helada") && f.Alerts.Any(a => a.Title == "Riesgo de estrés hídrico"),
            "weather thresholds issue critical frost and high water stress alerts");
        check(f.Emails.Count == 4, "high and critical alerts notify each distinct regional owner after save");
        f=new CropFixture();
        f.WeatherPoints=[new(f.Clock.Now.AddHours(3),0,0),new(f.Clock.Now.AddHours(6),30,1)];
        forecast=await f.ForecastCommands.Handle(new ImportClimateForecastCommand(1,Fixture.AccountId),default);
        check(forecast.Value![0].RainChance == 50 && f.Alerts.Count == 1 && f.Alerts[0].Severity == "HIGH", "rain chance counts wet intervals and one millimeter prevents water stress alert");
        var actions=f.Actions;
        var alertHandler=new AgroclimaticAlertIssuedEventHandler(f.Farming,f.Iam,f.Sender,actions,NullLogger<AgroclimaticAlertIssuedEventHandler>.Instance);
        var sent=f.Emails.Count;
        await alertHandler.Handle(new AgroclimaticAlertIssuedEvent("<script>","<b>risk</b>","HIGH","Lima",f.Clock.Now,"<source>"),default);
        check(f.Emails.Count == sent, "alert email is deferred until after commit");
        f.EmailFails=true;
        await actions.ExecuteAsync(default);
        check(f.Emails.Count == sent+1 && f.Emails[^1].Html.Contains("&lt;script&gt;") && !f.Emails[^1].Html.Contains("<script>"),
            "email HTML is escaped and a failed recipient does not stop the next one");
        await alertHandler.Handle(new AgroclimaticAlertIssuedEvent("Notice","Notice","LOW","Lima",f.Clock.Now,"Source"),default);
        await actions.ExecuteAsync(default);
        check(f.Emails.Count == sent+1, "low severity alert does not send email");

        var queue=new SatelliteImportQueue();
        var eventServices = new ServiceCollection();
        eventServices.AddLogging();
        eventServices.AddSingleton<ISatelliteImportQueue>(queue);
        eventServices.AddSingleton<IAfterCommitActions>(actions);
        eventServices.AddCortexMediator([typeof(FieldPlotPolygonLinkedEvent)]);
        await using var eventProvider = eventServices.BuildServiceProvider();
        var polygonEvents = eventProvider.GetRequiredService<IMediator>();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await using var jobs=queue.ReadAll(timeout.Token).GetAsyncEnumerator();
        var pending=jobs.MoveNextAsync().AsTask();
        await polygonEvents.PublishAsync(new FieldPlotPolygonLinkedEvent(1, "old"), default);
        check(!pending.IsCompleted, "polygon job is not enqueued before commit");
        await actions.ExecuteAsync(default); await pending;
        var before=f.ImageryCalls;
        await new SatelliteImportJobProcessor(f.Farming,f.ObservationCommands,NullLogger<SatelliteImportJobProcessor>.Instance).Process(jobs.Current,default);
        check(f.ImageryCalls == before, "automatic import discards jobs for a replaced polygon");
        var automatic=new CropFixture();
        await new SatelliteImportJobProcessor(automatic.Farming,automatic.ObservationCommands,NullLogger<SatelliteImportJobProcessor>.Instance).Process(new SatelliteImportJob(1,"polygon-1"),default);
        check(automatic.Observations.Count == 1, "automatic import processor saves a valid linked polygon capture");
        var failingAlerts=new CropFixture { FailAlerts=true };
        failingAlerts.WeatherPoints=[new(failingAlerts.Clock.Now,-4,0)];
        var keptForecast=await failingAlerts.ForecastCommands.Handle(new ImportClimateForecastCommand(1,Fixture.AccountId),default);
        check(keptForecast.IsSuccess && failingAlerts.Forecasts.Count == 1 && failingAlerts.Alerts.Count == 0,
            "a derived alert write failure preserves successful forecast import as in Spring");
        var cortexFixture=new CropFixture();
        await cortexFixture.ReportCommands.Handle(new RecordPestReportCommand(1,1,"Hojas amarillas y puntos","HIGH"),default);
        var registrations=new ServiceCollection();
        registrations.AddLogging();
        registrations.AddSingleton(cortexFixture.ReportRepository);
        registrations.AddCortexMediator([typeof(PestReport)]);
        await using(var provider=registrations.BuildServiceProvider())
        {
            var mediator=provider.GetRequiredService<IMediator>();
            await mediator.PublishAsync(new FieldInspectionCompletedEvent(1,1,1,cortexFixture.Clock.Now),default);
            check(cortexFixture.Reports[0].Status == "INSPECTED", "real Cortex registration dispatches inspection policy to its typed handler");
            await mediator.PublishAsync(new SowingDateRecordedEvent(1,day),default);
            check(true, "Cortex accepts source sowing event dispatch");
        }

        http.DefaultRequestHeaders.Authorization=new("Bearer",token);
        var response=await http.PostAsJsonAsync("/api/v1/pest-reports",new { plotId=1,reporterId=Fixture.AccountId,description="Hojas amarillas y puntos",severity="HIGH" });
        check(response.StatusCode == HttpStatusCode.Created, "HTTP pest report follows Spring authenticated contract");
        response=await http.PostAsJsonAsync("/api/v1/field-inspections",new { pestReportId=1,agronomistId=9,scheduledAt=HttpFixture.Clock.Now.AddHours(1) });
        check(response.StatusCode == HttpStatusCode.Created, "HTTP inspection scheduling returns 201");
        HttpFixture.Clock.Now=HttpFixture.Clock.Now.AddHours(1);
        response=await http.PostAsJsonAsync("/api/v1/field-inspections/1/completion",new { findings="Hallazgos suficientes" });
        check(response.StatusCode == HttpStatusCode.OK && HttpFixture.Reports[0].Status == "INSPECTED", "HTTP completion uses POST and updates pest report through policy");
        response=await http.PostAsJsonAsync("/api/v1/technical-prescriptions",new { pestReportId=1,agronomistId=9,product="Product",dosage="Dose",instructions="Instructions",applicationDate=day });
        check(response.StatusCode == HttpStatusCode.Created, "HTTP inspected report receives prescription");
        response=await http.PostAsync("/api/v1/technical-prescriptions/1/application",null);
        check(response.StatusCode == HttpStatusCode.OK, "HTTP prescription application uses POST");
        response=await http.PostAsJsonAsync("/api/v1/satellite-observations/imports",new { plotId=1,start=HttpFixture.Clock.Now.AddDays(-3),end=HttpFixture.Clock.Now });
        check(response.StatusCode == HttpStatusCode.OK, "HTTP satellite import resolves authenticated user from custom middleware");
        response=await http.PostAsJsonAsync("/api/v1/satellite-observations/imports/latest",new { plotId=1 });
        check(response.StatusCode == HttpStatusCode.OK && HttpFixture.Observations.Count == 1, "HTTP latest import reuses existing capture");
        var rasterPath = $"/api/v1/satellite-observations/{HttpFixture.Observations.Single().Id}/imagery";
        using var metadata = await http.GetAsync(rasterPath + "?plotId=1");
        check(metadata.StatusCode == HttpStatusCode.OK &&
              (await metadata.Content.ReadAsStringAsync()).Contains("NDWI"),
            "HTTP satellite metadata exposes available indices for a saved observation");
        using var tile = await http.GetAsync(rasterPath + "/NDVI/0/0/0?plotId=1");
        check(tile.StatusCode == HttpStatusCode.OK && tile.Content.Headers.ContentType?.MediaType == "image/png" &&
              tile.Headers.CacheControl?.NoStore == true && tile.Headers.Contains("X-Content-Type-Options"),
            "HTTP satellite tile serves PNG without client caching");
        using var mismatchedPlot = await http.GetAsync(rasterPath + "?plotId=2");
        check(mismatchedPlot.StatusCode == HttpStatusCode.NotFound, "HTTP imagery masks mismatched plot IDs");
        using var invalidTile = await http.GetAsync(rasterPath + "/NDVI/0/1/0?plotId=1");
        check(invalidTile.StatusCode == HttpStatusCode.BadRequest, "HTTP imagery rejects out-of-range tile coordinates");

        response=await http.PostAsJsonAsync("/api/v1/climate-forecasts/imports",new { plotId=1 });
        check(response.StatusCode == HttpStatusCode.NotFound && (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString()!.Contains("pronóstico"), "HTTP unavailable forecast returns localized 404");
        response=await http.PostAsJsonAsync("/api/v1/regional-bulletins",new { agronomistId=9,region="Lima",title="Bulletin" });
        check(response.StatusCode == HttpStatusCode.Created, "HTTP bulletin permits omitted content");
        response=await http.PostAsJsonAsync("/api/v1/satellite-observations/import",new { plotId=1 });
        check(response.StatusCode == HttpStatusCode.NotFound, "legacy singular satellite import route is removed");
        var api=await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var prefixes=new[] { "/api/v1/pest-reports","/api/v1/field-inspections","/api/v1/technical-prescriptions","/api/v1/regional-bulletins","/api/v1/satellite-observations","/api/v1/climate-forecasts","/api/v1/agroclimatic-alerts" };
        var count=api.GetProperty("paths").EnumerateObject().Where(p => prefixes.Any(prefix => p.Name.StartsWith(prefix))).Sum(p => p.Value.EnumerateObject().Count(op => new[] { "get","post","put","patch","delete" }.Contains(op.Name)));
        check(count == 22, "OpenAPI exposes Crop operations including both raster reads");
        await CropProviderChecks.Run(check);
    }
}
