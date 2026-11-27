using Microsoft.AspNetCore.Mvc;
using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class CertificationActionResultAssembler
{
    public static IActionResult Error(ControllerBase c, CertificationError e, ProblemDetailsFactory factory) => factory.CreateProblemDetails(c, e.ToString().EndsWith("NotFound") ? 404 : e == CertificationError.InvalidData ? 400 : e is CertificationError.MemberNotInCooperative or CertificationError.PlotNotOwnedByMember or CertificationError.BatchRuleViolation or CertificationError.CertificateRuleViolation ? 422 : 409, e, e.ToString());
    public static IActionResult ToActionResultFromResult<T>(ControllerBase c, Result<T> r, ProblemDetailsFactory factory, Func<T, IActionResult> success) => r.IsSuccess ? success(r.Value!) : r.Error is CertificationError e ? Error(c, e, factory) : factory.CreateProblemDetails(c.HttpContext, r.DomainError);
}
