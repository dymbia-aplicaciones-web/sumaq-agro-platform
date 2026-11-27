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
[Route("api/v1/campaign-ledgers/{campaignLedgerId:long}/expenses")]
[Produces("application/json")]
[Tags("Farming")]
public class CampaignLedgerExpensesController(ICampaignLedgerCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost("inputs")]
    [EndpointSummary("Record inputs expense")]
    [ProducesResponseType(typeof(CampaignLedgerResource),201)]
    public async Task<IActionResult> RecordInputExpense(long campaignLedgerId,RecordInputExpenseResource r,CancellationToken ct) => FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(RecordInputExpenseCommandFromResourceAssembler.ToCommandFromResource(campaignLedgerId,r),ct), problems, e => StatusCode(201, CampaignLedgerResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpPost("labor")]
    [EndpointSummary("Record labor expense")]
    [ProducesResponseType(typeof(CampaignLedgerResource),201)]
    public async Task<IActionResult> RecordDailyLaborExpense(long campaignLedgerId,RecordDailyLaborExpenseResource r,CancellationToken ct) => FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(RecordDailyLaborExpenseCommandFromResourceAssembler.ToCommandFromResource(campaignLedgerId,r),ct), problems, e => StatusCode(201, CampaignLedgerResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpPost("freight")]
    [EndpointSummary("Record freight expense")]
    [ProducesResponseType(typeof(CampaignLedgerResource),201)]
    public async Task<IActionResult> RecordFieldFreightExpense(long campaignLedgerId,RecordFieldFreightExpenseResource r,CancellationToken ct) => FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(RecordFieldFreightExpenseCommandFromResourceAssembler.ToCommandFromResource(campaignLedgerId,r),ct), problems, e => StatusCode(201, CampaignLedgerResourceFromEntityAssembler.ToResourceFromEntity(e)));
}
