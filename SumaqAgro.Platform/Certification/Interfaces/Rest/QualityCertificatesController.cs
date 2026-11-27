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
[Route("api/v1/quality-certificates")]
public sealed class QualityCertificatesController(IQualityCertificateCommandService commands,IHarvestCertificationQueryService queries,CertificationAccess access,ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost, EndpointSummary("Issue a quality certificate")]
    [ProducesResponseType<QualityCertificateResource>(201)]
    public async Task<IActionResult> Issue(IssueQualityCertificateResource resource,CancellationToken ct)
    {
        var user=HttpContext.GetAuthenticatedUser();
        if(user is null || user.Id.Value != resource.IssuedByUserId || !await access.ManagesBatch(user,resource.HarvestBatchId,ct)) return StatusCode(403);
        return CertificationActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(IssueQualityCertificateCommandFromResourceAssembler.ToCommandFromResource(resource),ct),problems,c => StatusCode(201,QualityCertificateResourceFromEntityAssembler.ToResourceFromEntity(c)));
    }
    [HttpGet, EndpointSummary("Get a certificate by number")]
    [ProducesResponseType<QualityCertificateResource>(200)]
    public async Task<IActionResult> Get([FromQuery,Required(ErrorMessage="Required")] string certificateNumber,CancellationToken ct)
    {
        var certificate=await queries.Handle(new GetQualityCertificateByNumberQuery(certificateNumber),ct);
        return certificate is not null && await access.CanReadBatch(HttpContext.GetAuthenticatedUser(),certificate.HarvestBatchId,ct) ? Ok(QualityCertificateResourceFromEntityAssembler.ToResourceFromEntity(certificate)) : CertificationActionResultAssembler.Error(this,CertificationError.QualityCertificateNotFound,problems);
    }
}
