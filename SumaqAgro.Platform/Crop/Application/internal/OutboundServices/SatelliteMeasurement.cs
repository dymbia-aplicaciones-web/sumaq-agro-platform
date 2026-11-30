namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public record SatelliteMeasurement(long Timestamp,string Source,double? Ndvi,double? Ndwi,double Clouds);
