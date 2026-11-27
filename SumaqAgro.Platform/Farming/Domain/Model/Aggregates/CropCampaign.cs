using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
namespace SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
public class CropCampaign : AggregateRoot
{
    private CropCampaign() { }
    public CropCampaign(long fieldPlotId, string season, string cropType, string seedVariety, bool customSeedVariety, DateOnly? sowingDate)
    {
        if (fieldPlotId <= 0) throw new ArgumentException("Plot id must be positive.");
        _ = new CropSeason(season);
        FieldPlotId = fieldPlotId; Season = season;
        SelectCrop(cropType); SpecifySeed(seedVariety, customSeedVariety);
        if (sowingDate is not null) RecordSowing(sowingDate.Value);
    }
    public CropCampaignId Id { get; private set; }
    public FieldPlotId FieldPlotId { get; private set; }
    public string Season { get; private set; } = "";
    public string CropType { get; private set; } = "";
    public string SeedVariety { get; private set; } = "";
    public bool CustomSeedVariety { get; private set; }
    public DateOnly? SowingDate { get; private set; }
    public string Status { get; private set; } = "IN_PROGRESS";
    public void OnStarted() => AddDomainEvent(new CropCampaignStartedEvent(Id, CropType));
    private void EnsureActive() { if (Status == "FINISHED") throw new InvalidOperationException("The campaign is finished."); }
    public void SelectCrop(string crop)
    {
        EnsureActive(); var value = crop?.Trim().ToUpperInvariant();
        if (value is not ("ANDEAN_POTATO" or "SPECIALTY_COFFEE")) throw new ArgumentException("Unsupported crop type.");
        CropType = value;
    }
    public void SpecifySeed(string variety, bool custom)
    {
        EnsureActive(); ArgumentException.ThrowIfNullOrWhiteSpace(variety);
        if (variety.Trim().Length > 60) throw new ArgumentException("Seed variety allows at most 60 characters.");
        SeedVariety = variety.Trim(); CustomSeedVariety = custom;
    }
    public void RecordSowing(DateOnly date) { EnsureActive(); SowingDate = date; AddDomainEvent(new SowingDateRecordedEvent(FieldPlotId, date)); }
    public void Close() { EnsureActive(); Status = "FINISHED"; AddDomainEvent(new CropCampaignClosedEvent(Id)); }
}
