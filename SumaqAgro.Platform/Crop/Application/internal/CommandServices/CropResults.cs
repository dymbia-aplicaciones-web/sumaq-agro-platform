using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Errors;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
internal static class CropResults
{
    public static Result<T> Fail<T>(CropError e) => Result<T>.Failure(CropErrors.For(e),e);
}
