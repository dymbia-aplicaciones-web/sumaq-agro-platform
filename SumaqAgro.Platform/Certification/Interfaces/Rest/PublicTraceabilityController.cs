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
[ApiController, Microsoft.AspNetCore.Authorization.AllowAnonymous, Produces("application/json"), Tags("Certification")]
[Route("api/v1/public/traceability")]
public sealed class PublicTraceabilityController(IHarvestCertificationQueryService queries,ProblemDetailsFactory problems) : ControllerBase
{
    [HttpGet, EndpointSummary("Verify a quality certificate")]
    [ProducesResponseType<PublicTraceabilityResource>(200)]
    public async Task<IActionResult> Get([FromQuery,Required(ErrorMessage="Required")] string number,[FromQuery,Required(ErrorMessage="Required")] string hash,CancellationToken ct)
    {
        string normalized;
        try { normalized=new Domain.Model.ValueObjects.CertificateHash(hash).Value; }
        catch(ArgumentException) { return CertificationActionResultAssembler.Error(this,CertificationError.InvalidData,problems); }
        var view=await queries.Handle(new GetQualityCertificateByPublicHashQuery(number,normalized),ct);
        return view is null ? CertificationActionResultAssembler.Error(this,CertificationError.QualityCertificateNotFound,problems) : Ok(PublicTraceabilityResourceFromEntityAssembler.ToResourceFromEntity(view));
    }
}
