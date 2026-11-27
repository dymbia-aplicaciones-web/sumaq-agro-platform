using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Application.QueryServices;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest;
[Authorize]
[ApiController]
[Route("api/v1/field-inspections")]
[Produces("application/json")]
[Tags("Crop")]
public class FieldInspectionsController(IFieldInspectionQueryService queries, IFieldInspectionCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("ScheduleFieldInspection")]
    [ProducesResponseType(typeof(FieldInspectionResource),201)]
    public async Task<IActionResult> Create(ScheduleFieldInspectionResource r,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(ScheduleFieldInspectionCommandFromResourceAssembler.ToCommandFromResource(r),ct),problems,e => StatusCode(201,FieldInspectionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpGet("{fieldInspectionId:long}")]
    [EndpointSummary("Get FieldInspection")]
    [ProducesResponseType(typeof(FieldInspectionResource), 200)]
    public async Task<IActionResult> Get(long fieldInspectionId,CancellationToken ct)
    {
        var e=await queries.Handle(new GetFieldInspectionByIdQuery(fieldInspectionId),ct);
        return e is null ? CropActionResultAssembler.Error(this,CropError.FieldInspectionNotFound,problems) : Ok(FieldInspectionResourceFromEntityAssembler.ToResourceFromEntity(e));
    }
    [HttpGet]
    [EndpointSummary("List FieldInspections")]
    [ProducesResponseType(typeof(FieldInspectionResource[]), 200)]
    public async Task<IActionResult> List([FromQuery,BindRequired,Range(1,long.MaxValue)] long plotId,CancellationToken ct) => Ok((await queries.Handle(new GetFieldInspectionsByPlotIdQuery(plotId),ct)).Select(FieldInspectionResourceFromEntityAssembler.ToResourceFromEntity));

}
