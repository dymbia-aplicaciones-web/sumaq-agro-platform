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
[Route("api/v1/harvest-batches/{harvestBatchId:long}/quality-certificates")]
public sealed class HarvestBatchQualityCertificatesController(IHarvestCertificationQueryService queries, CertificationAccess access, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpGet, EndpointSummary("Get the certificate of a harvest batch")]
    [ProducesResponseType<QualityCertificateResource>(200)]
    public async Task<IActionResult> Get(long harvestBatchId, CancellationToken ct)
    {
        if (!await access.CanReadBatch(HttpContext.GetAuthenticatedUser(), harvestBatchId, ct)) return NotFound();
        var certificate = await queries.Handle(new GetQualityCertificateByHarvestBatchIdQuery(harvestBatchId), ct);
        return certificate is null ? CertificationActionResultAssembler.Error(this, CertificationError.QualityCertificateNotFound, problems) : Ok(QualityCertificateResourceFromEntityAssembler.ToResourceFromEntity(certificate));
    }
}
