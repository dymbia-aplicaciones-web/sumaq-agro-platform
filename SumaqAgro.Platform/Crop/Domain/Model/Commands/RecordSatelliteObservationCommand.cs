namespace SumaqAgro.Platform.Crop.Domain.Model.Commands;
public record RecordSatelliteObservationCommand(long PlotId,DateTimeOffset CapturedAt,string Source,double? NdviMean,double? NdwiMean,double CloudCoveragePercent,double? SurfaceTempKelvin);
