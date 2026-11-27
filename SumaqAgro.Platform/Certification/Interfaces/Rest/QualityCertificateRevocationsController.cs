using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using SumaqAgro.Platform.Certification.Application.CommandServices;
using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Domain.Model.Queries;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using AuthorizeAttribute = SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes.AuthorizeAttribute;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest;

[ApiController, Authorize, Produces("application/json"), Tags("Certification")]
[Route("api/v1/quality-certificates/{qualityCertificateId:long}/revocation")]
public sealed class QualityCertificateRevocationsController(IQualityCertificateCommandService commands, IHarvestCertificationQueryService queries, CertificationAccess access, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost, EndpointSummary("Revoke a quality certificate")]
    [ProducesResponseType<QualityCertificateResource>(200)]
    public async Task<IActionResult> Post(long qualityCertificateId, CancellationToken ct)
    {
        var certificate = await queries.Handle(new GetQualityCertificateByIdQuery(qualityCertificateId), ct);
        if (certificate is null || !await access.ManagesBatch(HttpContext.GetAuthenticatedUser(), certificate.HarvestBatchId, ct)) return NotFound();
        return CertificationActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(new RevokeQualityCertificateCommand(qualityCertificateId), ct), problems, c => Ok(QualityCertificateResourceFromEntityAssembler.ToResourceFromEntity(c)));
    }
}
