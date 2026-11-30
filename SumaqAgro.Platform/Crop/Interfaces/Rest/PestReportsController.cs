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
[Route("api/v1/pest-reports")]
[Produces("application/json")]
[Tags("Crop")]
public class PestReportsController(IPestReportQueryService queries, IPestReportCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("RecordPestReport")]
    [ProducesResponseType(typeof(PestReportResource),201)]
    public async Task<IActionResult> Create(RecordPestReportResource r,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(RecordPestReportCommandFromResourceAssembler.ToCommandFromResource(r),ct),problems,e => StatusCode(201,PestReportResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpGet("{pestReportId:long}")]
    [EndpointSummary("Get PestReport")]
    [ProducesResponseType(typeof(PestReportResource), 200)]
    public async Task<IActionResult> Get(long pestReportId,CancellationToken ct)
    {
        var e=await queries.Handle(new GetPestReportByIdQuery(pestReportId),ct);
        return e is null ? CropActionResultAssembler.Error(this,CropError.PestReportNotFound,problems) : Ok(PestReportResourceFromEntityAssembler.ToResourceFromEntity(e));
    }
    [HttpGet]
    [EndpointSummary("List PestReports")]
    [ProducesResponseType(typeof(PestReportResource[]), 200)]
    public async Task<IActionResult> List([FromQuery,BindRequired,Range(1,long.MaxValue)] long plotId,CancellationToken ct) => Ok((await queries.Handle(new GetPestReportsByPlotIdQuery(plotId),ct)).Select(PestReportResourceFromEntityAssembler.ToResourceFromEntity));
    [HttpDelete("{pestReportId:long}")]
    [EndpointSummary("Delete pest report")]
    [ProducesResponseType(typeof(DeletionResponse), 200)]
    public async Task<IActionResult> Delete(long pestReportId,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(new DeletePestReportCommand(pestReportId),ct),problems,id => Ok(new DeletionResponse($"Pest report with ID {id} successfully deleted.")));

}
