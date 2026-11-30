using SumaqAgro.Platform.Shared.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Events;
public record SatelliteObservationRecordedEvent(long PlotId,DateTimeOffset CapturedAt,string ObservationSource,
    NdviIndex? NdviMean,NdwiIndex? NdwiMean,Percentage CloudCoveragePercent,double? SurfaceTempKelvin) : IEvent;
