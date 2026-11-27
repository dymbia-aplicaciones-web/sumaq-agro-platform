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
[Route("api/v1/field-plots/{fieldPlotId:long}/soil-baseline")]
[Produces("application/json")]
[Tags("Farming")]
public class FieldPlotSoilBaselinesController(IFieldPlotCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPut]
    [EndpointSummary("Record the soil baseline")]
    [ProducesResponseType(typeof(FieldPlotResource), 200)]
    public async Task<IActionResult> Put(long fieldPlotId,SoilBaselineResource r,CancellationToken ct)
    {
        if (r.RecordedAt > DateOnly.FromDateTime(DateTime.Today)) return FarmingActionResultAssembler.Error(this,FarmingError.InvalidData,problems);
        return FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(RecordSoilBaselineCommandFromResourceAssembler.ToCommandFromResource(fieldPlotId,r),ct), problems, e => StatusCode(200, FieldPlotResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }
}
