using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SumaqAgro.Platform.Farming.Application.CommandServices;
using SumaqAgro.Platform.Farming.Application.QueryServices;
using SumaqAgro.Platform.Farming.Domain.Model;
using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Domain.Model.Queries;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest;
[Authorize]
[ApiController]
[Route("api/v1/field-plots/{fieldPlotId:long}/crop-campaigns")]
[Produces("application/json")]
[Tags("Farming")]
public class FieldPlotCropCampaignsController(ICropCampaignQueryService queries) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List crop campaigns of a plot")]
    [ProducesResponseType(typeof(CropCampaignResource[]), 200)]
    public async Task<IActionResult> List(long fieldPlotId,CancellationToken ct) => Ok((await queries.Handle(new GetCropCampaignsByPlotQuery(fieldPlotId),ct)).Select(CropCampaignResourceFromEntityAssembler.ToResourceFromEntity));
}
