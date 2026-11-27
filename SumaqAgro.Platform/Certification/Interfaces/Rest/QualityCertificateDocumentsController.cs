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

using Microsoft.AspNetCore.WebUtilities;
using SumaqAgro.Platform.Certification.Infrastructure.Documents;
[ApiController, Authorize, Produces("application/json"), Tags("Certification")]
[Route("api/v1/quality-certificates/{qualityCertificateId:long}/document")]
public sealed class QualityCertificateDocumentsController(IHarvestCertificationQueryService queries, CertificationAccess access, CertificatePdf pdf, IConfiguration configuration, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpGet, Produces("application/pdf"), EndpointSummary("Download a quality certificate with its verification QR")]
    [ProducesResponseType(typeof(byte[]),200,"application/pdf")]
    public async Task<IActionResult> Get(long qualityCertificateId, CancellationToken ct)
    {
        var certificate = await queries.Handle(new GetQualityCertificateByIdQuery(qualityCertificateId), ct);
        if (certificate is null) return NotFound();
        var batch = await queries.Handle(new GetHarvestBatchByIdQuery(certificate.HarvestBatchId), ct);
        if (batch is null || !await access.CanRead(HttpContext.GetAuthenticatedUser(), batch, ct)) return NotFound();
        if (certificate.Status != "ACTIVE") return CertificationActionResultAssembler.Error(this, CertificationError.CertificateRevoked, problems);
        var origin = configuration["Certification:PublicBaseUrl"] ?? "http://localhost:5192";
        var url = QueryHelpers.AddQueryString(origin.TrimEnd('/') + "/api/v1/public/traceability", new Dictionary<string, string?> { ["number"] = certificate.CertificateNumber, ["hash"] = certificate.CertificateHash });
        return File(pdf.Render(certificate, batch, url), "application/pdf", $"sumaqagro-certificate-{certificate.Id}.pdf");
    }
}
