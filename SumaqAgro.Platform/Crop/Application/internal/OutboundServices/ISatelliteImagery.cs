namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public interface ISatelliteImagery { Task<SatelliteMeasurement?> FindLatestAsync(string polygonId,long start,long end,CancellationToken ct); }
