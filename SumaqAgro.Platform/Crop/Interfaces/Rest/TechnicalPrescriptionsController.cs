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
[Route("api/v1/technical-prescriptions")]
[Produces("application/json")]
[Tags("Crop")]
public class TechnicalPrescriptionsController(ITechnicalPrescriptionQueryService queries, ITechnicalPrescriptionCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("IssueTechnicalPrescription")]
    [ProducesResponseType(typeof(TechnicalPrescriptionResource),201)]
    public async Task<IActionResult> Create(IssueTechnicalPrescriptionResource r,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(IssueTechnicalPrescriptionCommandFromResourceAssembler.ToCommandFromResource(r),ct),problems,e => StatusCode(201,TechnicalPrescriptionResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpGet("{technicalPrescriptionId:long}")]
    [EndpointSummary("Get TechnicalPrescription")]
    [ProducesResponseType(typeof(TechnicalPrescriptionResource), 200)]
    public async Task<IActionResult> Get(long technicalPrescriptionId,CancellationToken ct)
    {
        var e=await queries.Handle(new GetTechnicalPrescriptionByIdQuery(technicalPrescriptionId),ct);
        return e is null ? CropActionResultAssembler.Error(this,CropError.TechnicalPrescriptionNotFound,problems) : Ok(TechnicalPrescriptionResourceFromEntityAssembler.ToResourceFromEntity(e));
    }
    [HttpGet]
    [EndpointSummary("List TechnicalPrescriptions")]
    [ProducesResponseType(typeof(TechnicalPrescriptionResource[]), 200)]
    public async Task<IActionResult> List([FromQuery,BindRequired,Range(1,long.MaxValue)] long plotId,CancellationToken ct) => Ok((await queries.Handle(new GetTechnicalPrescriptionsByPlotIdQuery(plotId),ct)).Select(TechnicalPrescriptionResourceFromEntityAssembler.ToResourceFromEntity));

}
