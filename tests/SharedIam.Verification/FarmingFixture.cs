using System.Reflection;
using SumaqAgro.Platform.Farming.Application.Internal.CommandServices;
using SumaqAgro.Platform.Farming.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Farming.Application.Internal.QueryServices;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using SumaqAgro.Platform.Subscriptions.Interfaces.Acl;
using Microsoft.Extensions.Logging.Abstractions;

namespace SharedIam.Verification;

internal sealed class FarmingFixture
{
    public List<FieldPlot> Plots = [];
    public List<CropCampaign> Campaigns = [];
    public List<CampaignLedger> Ledgers = [];
    public int? Limit = 4;
    public bool ManagesMember = true;
    public int Writes, Commits, MonitoringCalls;
    public string? PolygonId = "polygon-test", PreviousPolygon;
    public readonly AfterCommitActions Actions = new(NullLogger<AfterCommitActions>.Instance);
    public IFieldPlotRepository PlotRepository { get; }
    public ICropCampaignRepository CampaignRepository { get; }
    public ICampaignLedgerRepository LedgerRepository { get; }
    public IUnitOfWork UnitOfWork { get; }
    public IPolygonMonitoring Monitoring { get; }
    public IExternalSubscriptionsService Subscriptions { get; }
    public IExternalProfilesService Profiles { get; }
    public FieldPlotCommandService PlotCommands { get; }
    public CropCampaignCommandService CampaignCommands { get; }
    public CampaignLedgerCommandService LedgerCommands { get; }
    public FieldPlotQueryService PlotQueries { get; }
    public CropCampaignQueryService CampaignQueries { get; }
    public CampaignLedgerQueryService LedgerQueries { get; }

    public FarmingFixture()
    {
        PlotRepository = Stub.For<IFieldPlotRepository>((method,args) => method.Name switch
        {
            "FindByIdAsync" or "FindByIdAsNoTrackingAsync" => Task.FromResult(Plots.SingleOrDefault(p => p.Id.Value == (long)args![0]!)),
            "ExistsName" => Task.FromResult(Plots.Any(p => p.OwnerUserId == (long)args![0]! && p.Name.Equals((string)args[1]!,StringComparison.OrdinalIgnoreCase))),
            "CountByOwner" => Task.FromResult(Plots.Count(p => p.OwnerUserId == (long)args![0]!)),
            "CountByCooperative" => Task.FromResult(Plots.Count(p => p.CooperativeId == (long)args![0]!)),
            "FindByOwner" => Task.FromResult<IEnumerable<FieldPlot>>(Plots.Where(p => p.OwnerUserId == (long)args![0]!).ToArray()),
            "FindByRegion" => Task.FromResult<IEnumerable<FieldPlot>>(Plots.Where(p => p.Region == (string)args![0]!).ToArray()),
            "AddAsync" => Add(Plots, (FieldPlot)args![0]!, new FieldPlotId(Plots.Count + 1)),
            _ => throw new NotSupportedException(method.Name)
        });
        CampaignRepository = Stub.For<ICropCampaignRepository>((method,args) => method.Name switch
        {
            "FindByIdAsync" or "FindByIdAsNoTrackingAsync" => Task.FromResult(Campaigns.SingleOrDefault(p => p.Id.Value == (long)args![0]!)),
            "HasActive" => Task.FromResult(Campaigns.Any(c => c.FieldPlotId.Value == (long)args![0]! && c.Status == "IN_PROGRESS")),
            "FindByPlot" => Task.FromResult<IEnumerable<CropCampaign>>(Campaigns.Where(c => c.FieldPlotId.Value == (long)args![0]!).ToArray()),
            "AddAsync" => Add(Campaigns, (CropCampaign)args![0]!, new CropCampaignId(Campaigns.Count + 1)),
            _ => throw new NotSupportedException(method.Name)
        });
        LedgerRepository = Stub.For<ICampaignLedgerRepository>((method,args) => method.Name switch
        {
            "FindByIdAsync" or "FindByIdAsNoTrackingAsync" => Task.FromResult(Ledgers.SingleOrDefault(l => l.Id == (long)args![0]!)),
            "FindByCampaign" => Task.FromResult(Ledgers.SingleOrDefault(l => l.CropCampaignId.Value == (long)args![0]!)),
            "AddAsync" => Add(Ledgers, (CampaignLedger)args![0]!, (long)Ledgers.Count + 1),
            _ => throw new NotSupportedException(method.Name)
        });
        UnitOfWork = Stub.For<IUnitOfWork>((_,_) => Save());
        Monitoring = Stub.For<IPolygonMonitoring>((_,args) =>
        {
            MonitoringCalls++; PreviousPolygon = (string?)args![0]; return Task.FromResult(PolygonId);
        });
        var accountLock = Stub.For<ISubscriptionAccountLock>((method,_) =>
        {
            if (method.Name == "DisposeAsync") return ValueTask.CompletedTask;
            Commits++; return Task.CompletedTask;
        });
        Subscriptions = Stub.For<IExternalSubscriptionsService>((method,_) => method.Name == "LockAccount" ? Task.FromResult(accountLock) : Task.FromResult(Limit));
        Profiles = Stub.For<IExternalProfilesService>((_,_) => Task.FromResult(ManagesMember));
        PlotCommands = new(PlotRepository,UnitOfWork,Subscriptions,Profiles);
        CampaignCommands = new(CampaignRepository,PlotRepository,UnitOfWork);
        LedgerCommands = new(LedgerRepository,UnitOfWork);
        PlotQueries = new(PlotRepository); CampaignQueries = new(CampaignRepository); LedgerQueries = new(LedgerRepository);
    }
    private static Task Add<T>(List<T> list,T value,object id)
    {
        typeof(T).GetProperty("Id",BindingFlags.Public | BindingFlags.Instance)!.SetValue(value,id);
        list.Add(value); return Task.CompletedTask;
    }
    private async Task Save()
    {
        // Run the real handlers with staged aggregate events. Database transaction behavior is not simulated.
        var roots = Plots.Cast<AggregateRoot>().Concat(Campaigns).ToArray();
        var events = roots.SelectMany(a => a.DomainEvents).ToArray();
        foreach (var root in roots) root.ClearDomainEvents();
        foreach (var e in events)
            switch (e)
            {
                case CropCampaignStartedEvent started: await new CropCampaignStartedEventHandler(LedgerRepository).Handle(started,default); break;
                case CropCampaignClosedEvent closed: await new CropCampaignClosedEventHandler(LedgerRepository,NullLogger<CropCampaignClosedEventHandler>.Instance).Handle(closed,default); break;
                case PlotBoundaryDelineatedEvent polygon: await new PlotBoundaryDelineatedEventHandler(Monitoring,PlotRepository,Actions,UnitOfWork).Handle(polygon,default); break;
            }
        Writes++;
        await Actions.ExecuteAsync(default);
    }
}
