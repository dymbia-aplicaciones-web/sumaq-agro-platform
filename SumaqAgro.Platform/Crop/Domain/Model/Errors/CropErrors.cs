using SumaqAgro.Platform.Shared.Domain.Model.Errors;
namespace SumaqAgro.Platform.Crop.Domain.Model.Errors;
public static class CropErrors
{
    public static Error For(CropError e) => e.ToString().EndsWith("NotFound") ? Error.NotFound("Crop."+e,e.ToString()) : e == CropError.InvalidData ? Error.Validation("Crop."+e,e.ToString()) : e is CropError.ProviderUnavailable or CropError.InternalServerError ? Error.Failure("Crop."+e,e.ToString()) : Error.Conflict("Crop."+e,e.ToString());
}
