using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
using SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;

namespace SharedIam.Verification;

internal sealed class CropFixture
{
    public readonly List<PestReport> Reports=[];
    public readonly List<FieldInspection> Inspections=[];
    public readonly List<TechnicalPrescription> Prescriptions=[];
    public readonly List<RegionalBulletin> Bulletins=[];
    public readonly List<SatelliteObservation> Observations=[];
    public readonly List<ClimateForecast> Forecasts=[];
    public readonly List<AgroclimaticAlert> Alerts=[];
    public readonly List<(string Email,string Html)> Emails=[];
    public readonly AfterCommitActions Actions=new(NullLogger<AfterCommitActions>.Instance);
    public long? Owner=Fixture.AccountId;
    public string Polygon="polygon-1", Region="Lima";
    public int Writes,ImageryCalls;
    public bool ProviderFails,EmailFails,FailAlerts;
    public Func<int,SatelliteMeasurement?>? Captures;
    public List<ForecastPoint> WeatherPoints=[];
    public List<long> RegionOwners=[1,2,1];
    public MutableClock Clock { get; }=new();
    public IConfiguration Configuration { get; }=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> { ["Crop:Satellite:ArchiveStart"]="2024-01-01T00:00:00Z" }).Build();
    public IPestReportRepository ReportRepository { get; }
    public IFieldInspectionRepository InspectionRepository { get; }
    public ITechnicalPrescriptionRepository PrescriptionRepository { get; }
    public IRegionalBulletinRepository BulletinRepository { get; }
    public ISatelliteObservationRepository ObservationRepository { get; }
    public IClimateForecastRepository ForecastRepository { get; }
    public IAgroclimaticAlertRepository AlertRepository { get; }
    public IExternalFarmingService Farming { get; }
    public IExternalIamService Iam { get; }
    public IEmailSender Sender { get; }
    public IUnitOfWork UnitOfWork { get; }
    public ISatelliteImagery Imagery { get; }
    public IWeatherForecasting Weather { get; }
    public PestReportCommandService ReportCommands { get; }
    public FieldInspectionCommandService InspectionCommands { get; }
    public TechnicalPrescriptionCommandService PrescriptionCommands { get; }
    public RegionalBulletinCommandService BulletinCommands { get; }
    public SatelliteObservationCommandService ObservationCommands { get; }
    public ClimateForecastCommandService ForecastCommands { get; }
    public AgroclimaticAlertCommandService AlertCommands { get; }
    public CropFixture()
    {
        ReportRepository=Repository<IPestReportRepository,PestReport>(Reports);
        InspectionRepository=Repository<IFieldInspectionRepository,FieldInspection>(Inspections);
        PrescriptionRepository=Repository<ITechnicalPrescriptionRepository,TechnicalPrescription>(Prescriptions);
        BulletinRepository=Repository<IRegionalBulletinRepository,RegionalBulletin>(Bulletins);
        ObservationRepository=Repository<ISatelliteObservationRepository,SatelliteObservation>(Observations);
        ForecastRepository=Repository<IClimateForecastRepository,ClimateForecast>(Forecasts);
        AlertRepository=Repository<IAgroclimaticAlertRepository,AgroclimaticAlert>(Alerts);
        Farming=Stub.For<IExternalFarmingService>((method,_) => method.Name switch
        {
            "FetchOwner" => Task.FromResult(Owner),
            "FetchPolygon" => Task.FromResult(Polygon),
            "FetchRegion" => Task.FromResult(Region),
            "FetchOwnersByRegion" => Task.FromResult<IReadOnlyCollection<long>>(RegionOwners),
            _ => throw new NotSupportedException(method.Name)
        });
        Iam=Stub.For<IExternalIamService>((_,args) => Task.FromResult($"producer{args![0]}@example.com"));
        Sender=Stub.For<IEmailSender>((method,args) =>
        {
            if(method.Name == "get_IsEnabled") return true;
            if(EmailFails && (string)args![0]! == "producer1@example.com") throw new InvalidOperationException("provider outage");
            Emails.Add(((string)args![0]!, (string)args[2]!)); return Task.CompletedTask;
        });
        Imagery=Stub.For<ISatelliteImagery>((_,_) =>
        {
            ImageryCalls++;
            if(ProviderFails) throw new MonitoringUnavailableException();
            return Task.FromResult(Captures is null ? new SatelliteMeasurement(Clock.Now.AddDays(-1).ToUnixTimeSeconds(),"S2",0.5,0.2,10) : Captures(ImageryCalls));
        });
        Weather=Stub.For<IWeatherForecasting>((_,_) =>
        {
            if(ProviderFails) throw new MonitoringUnavailableException();
            return Task.FromResult<IReadOnlyList<ForecastPoint>>(WeatherPoints);
        });
        UnitOfWork=Stub.For<IUnitOfWork>((_,_) => Save());
        ReportCommands=new(ReportRepository,UnitOfWork);
        InspectionCommands=new(InspectionRepository,ReportRepository,UnitOfWork,Clock);
        PrescriptionCommands=new(PrescriptionRepository,ReportRepository,UnitOfWork,Clock);
        BulletinCommands=new(BulletinRepository,UnitOfWork,Clock);
        AlertCommands=new(AlertRepository,UnitOfWork);
        ObservationCommands=new(ObservationRepository,Farming,Imagery,UnitOfWork,Clock,Configuration);
        ForecastCommands=new(ForecastRepository,AlertCommands,Farming,Weather,UnitOfWork,Clock);
    }
    private TRepo Repository<TRepo,T>(List<T> rows) where TRepo:class where T:AggregateRoot
    {
        long Id(T value)=>(long)typeof(T).GetProperty("Id")!.GetValue(value)!;
        return Stub.For<TRepo>((method,args) =>
        {
            switch(method.Name)
            {
                case "FindByIdAsync": case "FindByIdAsNoTrackingAsync": return Task.FromResult(rows.SingleOrDefault(r => Id(r) == (long)args![0]!));
                case "AddAsync":
                    if(FailAlerts && typeof(T) == typeof(AgroclimaticAlert)) throw new Microsoft.EntityFrameworkCore.DbUpdateException("simulated alert write failure");
                    typeof(T).GetProperty("Id")!.SetValue(args![0],(long)rows.Count+1); rows.Add((T)args[0]!); return Task.CompletedTask;
                case "Remove": rows.Remove((T)args![0]!); return null;
                case "ExistsForReport": return Task.FromResult(rows.Any(r => (long)typeof(T).GetProperty("PestReportId")!.GetValue(r)! == (long)args![0]!));
                case "FindCapture": return Task.FromResult(rows.Cast<SatelliteObservation>().FirstOrDefault(r => r.PlotId == (long)args![0]! && r.CapturedAt == (DateTimeOffset)args[1]! && r.Source == (string)args[2]!));
                case "FindImportKey": return Task.FromResult(rows.Cast<SatelliteObservation>().FirstOrDefault(r => r.ImportKey == (string)args![0]!));
                case "FillMissingIndices":
                    var parameters = args!;
                    var observation = rows.Cast<SatelliteObservation>().Single(r => r.Id == (long)parameters[0]!);
                    typeof(SatelliteObservation).GetProperty(nameof(SatelliteObservation.NdviMean))!.SetValue(observation, observation.NdviMean ?? (double?)parameters[1]);
                    typeof(SatelliteObservation).GetProperty(nameof(SatelliteObservation.NdwiMean))!.SetValue(observation, observation.NdwiMean ?? (double?)parameters[2]);
                    return Task.FromResult(observation);
                case "DiscardPending": rows.Remove((T)args![0]!); return null;
                default:
                    if(method.Name.StartsWith("FindBy"))
                    {
                        var property=typeof(T).GetProperty(method.Name[6..])!;
                        return Task.FromResult<IEnumerable<T>>(rows.Where(r => Equals(property.GetValue(r),args![0])).ToArray());
                    }
                    throw new NotSupportedException(method.Name);
            }
        });
    }
    private async Task Save()
    {
        var roots=Reports.Cast<AggregateRoot>().Concat(Inspections).Concat(Prescriptions).Concat(Bulletins).Concat(Observations).Concat(Forecasts).Concat(Alerts).ToArray();
        var events=roots.SelectMany(r => r.DomainEvents).ToArray(); foreach(var root in roots) root.ClearDomainEvents();
        foreach(var e in events)
            switch(e)
            {
                case FieldInspectionCompletedEvent completed: await new FieldInspectionCompletedEventHandler(ReportRepository,NullLogger<FieldInspectionCompletedEventHandler>.Instance).Handle(completed,default); break;
                case AgroclimaticAlertIssuedEvent alert: await new AgroclimaticAlertIssuedEventHandler(Farming,Iam,Sender,Actions,NullLogger<AgroclimaticAlertIssuedEventHandler>.Instance).Handle(alert,default); break;
            }
        Writes++; await Actions.ExecuteAsync(default);
    }
    internal sealed class MutableClock : TimeProvider
    {
        public DateTimeOffset Now=new(2026,1,2,2,30,0,TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow()=>Now;
    }
}
