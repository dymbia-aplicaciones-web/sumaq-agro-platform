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
[Route("api/v1/crop-campaigns/{cropCampaignId:long}/campaign-ledger")]
[Produces("application/json")]
[Tags("Farming")]
public class CropCampaignLedgersController(ICampaignLedgerQueryService queries, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get a crop campaign's cost ledger")]
    [ProducesResponseType(typeof(CampaignLedgerResource), 200)]
    public async Task<IActionResult> Get(long cropCampaignId,CancellationToken ct)
    {
        var e = await queries.Handle(new GetCampaignLedgerByCropCampaignIdQuery(cropCampaignId),ct);
        return e is null ? FarmingActionResultAssembler.Error(this,FarmingError.LedgerNotFound,problems) : Ok(CampaignLedgerResourceFromEntityAssembler.ToResourceFromEntity(e));
    }
}
