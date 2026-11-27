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
[Route("api/v1/crop-campaigns/{cropCampaignId:long}/closures")]
[Produces("application/json")]
[Tags("Farming")]
public class CropCampaignClosuresController(ICropCampaignCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Close a crop campaign")]
    [ProducesResponseType(typeof(ClosureResponse), 200)]
    public async Task<IActionResult> Close(long cropCampaignId,CancellationToken ct) => FarmingActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(new CloseCropCampaignCommand(cropCampaignId),ct),problems,_ => Ok(new ClosureResponse("Crop campaign closed successfully")));
}
