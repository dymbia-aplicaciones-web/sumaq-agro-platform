using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
public class SatelliteObservation : AggregateRoot
{
    private SatelliteObservation() { }
    public SatelliteObservation(long plotId, DateTimeOffset capturedAt, string source, double? ndviMean, double? ndwiMean, double cloudCoveragePercent, double? surfaceTempKelvin)
    {
        if (plotId <= 0 || (ndviMean is null && ndwiMean is null)) throw new ArgumentException("Plot and vegetation index required.");
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        if (ndviMean is { } ndvi) _=new NdviIndex(ndvi); if (ndwiMean is { } ndwi) _=new NdwiIndex(ndwi); _=new Percentage(cloudCoveragePercent);
        if (surfaceTempKelvin is { } temp && (!double.IsFinite(temp) || temp < 0)) throw new ArgumentException("Invalid surface temperature.");
        PlotId=plotId; CapturedAt=capturedAt.ToUniversalTime(); Source=source.Trim(); NdviMean=ndviMean; NdwiMean=ndwiMean; CloudCoveragePercent=cloudCoveragePercent; SurfaceTempKelvin=surfaceTempKelvin;
        AddDomainEvent(new SatelliteObservationRecordedEvent(plotId,CapturedAt,Source,ndviMean is null ? null : new NdviIndex(ndviMean.Value),ndwiMean is null ? null : new NdwiIndex(ndwiMean.Value),new Percentage(cloudCoveragePercent),surfaceTempKelvin));
    }

    public string? ImportKey { get; private set; }
    public void MarkImported(string key) => ImportKey = key;

    public long Id { get; private set; }
    public long PlotId { get; private set; }
    public DateTimeOffset CapturedAt { get; private set; }
    public string Source { get; private set; } = "";
    public double? NdviMean { get; private set; }
    public double? NdwiMean { get; private set; }
    public double CloudCoveragePercent { get; private set; }
    public double? SurfaceTempKelvin { get; private set; }
}
