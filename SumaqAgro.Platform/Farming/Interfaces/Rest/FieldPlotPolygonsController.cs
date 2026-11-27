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
[Route("api/v1/field-plots/{fieldPlotId:long}/polygon")]
[Produces("application/json")]
[Tags("Farming")]
public class FieldPlotPolygonsController(IFieldPlotCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPut]
    [EndpointSummary("Delineate a plot polygon")]
    [ProducesResponseType(typeof(FieldPlotResource), 200)]
    public async Task<IActionResult> Put(long fieldPlotId,DelineatePlotBoundaryResource r,CancellationToken ct) => FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(DelineateFieldPlotCommandFromResourceAssembler.ToCommandFromResource(fieldPlotId,r),ct), problems, e => StatusCode(200, FieldPlotResourceFromEntityAssembler.ToResourceFromEntity(e)));
}
