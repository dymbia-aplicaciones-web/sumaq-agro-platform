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
[Route("api/v1/field-plots")]
[Produces("application/json")]
[Tags("Farming")]
public class FieldPlotsController(IFieldPlotCommandService commands, IFieldPlotQueryService queries, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Register a field plot")]
    [ProducesResponseType(typeof(FieldPlotResource),201)]
    public async Task<IActionResult> Register(RegisterFieldPlotResource r, CancellationToken ct)
    {
        var user = HttpContext.GetAuthenticatedUser()!;
        var role = r.CooperativeId is null ? ERoles.Farmer : ERoles.CooperativeDirector;
        if (!user.HasRole(role) || user.Id.Value != r.OwnerUserId) return StatusCode(403);
        return FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(RegisterFieldPlotCommandFromResourceAssembler.ToCommandFromResource(user.Id.Value,r),ct), problems, e => StatusCode(201, FieldPlotResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }
    [HttpGet("{fieldPlotId:long}")]
    [EndpointSummary("Get a field plot")]
    [ProducesResponseType(typeof(FieldPlotResource), 200)]
    public async Task<IActionResult> Get(long fieldPlotId, CancellationToken ct)
    {
        var e = await queries.Handle(new GetFieldPlotByIdQuery(fieldPlotId),ct);
        return e is null ? FarmingActionResultAssembler.Error(this,FarmingError.PlotNotFound,problems) : Ok(FieldPlotResourceFromEntityAssembler.ToResourceFromEntity(e));
    }
    [HttpGet]
    [EndpointSummary("List a producer's field plots")]
    [ProducesResponseType(typeof(FieldPlotResource[]), 200)]
    public async Task<IActionResult> List([FromQuery,BindRequired] long ownerUserId,CancellationToken ct) => Ok((await queries.Handle(new GetFieldPlotsByOwnerQuery(ownerUserId),ct)).Select(FieldPlotResourceFromEntityAssembler.ToResourceFromEntity));
}
