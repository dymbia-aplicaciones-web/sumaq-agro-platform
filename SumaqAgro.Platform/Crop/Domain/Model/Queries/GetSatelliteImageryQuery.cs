namespace SumaqAgro.Platform.Crop.Domain.Model.Queries;

public sealed record GetSatelliteImageryQuery(long ObservationId, long PlotId, long ViewerId);
public sealed record GetSatelliteTileQuery(GetSatelliteImageryQuery Capture, string Index, int Zoom, int X, int Y);
