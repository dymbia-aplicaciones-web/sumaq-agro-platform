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
[Route("api/v1/campaign-ledgers/{campaignLedgerId:long}/yield-estimate")]
[Produces("application/json")]
[Tags("Farming")]
public class CampaignLedgerYieldEstimatesController(ICampaignLedgerCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPut]
    [EndpointSummary("Estimate campaign yield")]
    [ProducesResponseType(typeof(CampaignLedgerResource), 200)]
    public async Task<IActionResult> Put(long campaignLedgerId,EstimateCampaignYieldResource r,CancellationToken ct) => FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(EstimateCampaignYieldCommandFromResourceAssembler.ToCommandFromResource(campaignLedgerId,r),ct), problems, e => StatusCode(200, CampaignLedgerResourceFromEntityAssembler.ToResourceFromEntity(e)));
}
