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
[Route("api/v1/harvest-batches/{harvestBatchId:long}/sample")]
public sealed class HarvestBatchSamplesController(IHarvestBatchCommandService commands, CertificationAccess access, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost, EndpointSummary("Extract a representative sample")]
    [ProducesResponseType<HarvestBatchResource>(200)]
    public async Task<IActionResult> Post(long harvestBatchId, ExtractRepresentativeSampleResource resource, CancellationToken ct)
    {
        if (!await access.ManagesBatch(HttpContext.GetAuthenticatedUser(), harvestBatchId, ct)) return NotFound();
        return CertificationActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(ExtractRepresentativeSampleCommandFromResourceAssembler.ToCommandFromResource(harvestBatchId, resource), ct), problems, b => Ok(HarvestBatchResourceFromEntityAssembler.ToResourceFromEntity(b)));
    }
}
