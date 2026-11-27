using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class CropActionResultAssembler
{
    public static IActionResult Error(ControllerBase c,CropError e,ProblemDetailsFactory factory) => factory.CreateProblemDetails(c,e.ToString().EndsWith("NotFound") ? 404 : e == CropError.InvalidData ? 400 : e is CropError.ProviderUnavailable or CropError.InternalServerError ? 500 : 409,e,e.ToString());
    public static IActionResult ToActionResultFromResult<T>(ControllerBase c,Result<T> r,ProblemDetailsFactory factory,Func<T,IActionResult> success) => r.IsSuccess ? success(r.Value!) : r.Error is CropError e ? Error(c,e,factory) : factory.CreateProblemDetails(c.HttpContext,r.DomainError);
}
