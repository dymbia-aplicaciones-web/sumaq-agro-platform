using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
using SumaqAgro.Platform.Farming.Domain.Model;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class FarmingActionResultAssembler
{
    private static int Status(FarmingError e) => e switch
    {
        FarmingError.PlotNotFound or FarmingError.CampaignNotFound or FarmingError.LedgerNotFound or FarmingError.MemberNotFound => 404,
        FarmingError.InvalidData => 400,
        FarmingError.PlotPlanRequired or FarmingError.PlotQuotaExceeded => 422,
        FarmingError.InternalServerError => 500,
        _ => 409
    };
    public static IActionResult Error(ControllerBase c, FarmingError e, ProblemDetailsFactory factory) => factory.CreateProblemDetails(c, Status(e), e, e.ToString());
    public static IActionResult ToActionResultFromResult<T>(ControllerBase c, Result<T> r, ProblemDetailsFactory factory, Func<T,IActionResult> success) =>
        r.IsSuccess ? success(r.Value!) : r.Error is FarmingError e ? Error(c,e,factory) : factory.CreateProblemDetails(c.HttpContext,r.DomainError);
}
