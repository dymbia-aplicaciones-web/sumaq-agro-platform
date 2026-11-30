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
[Route("api/v1/satellite-observations/imports")]
[Produces("application/json")]
[Tags("Crop")]
public class SatelliteObservationImportsController(ISatelliteObservationCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Import satellite observation in date range")]
    [ProducesResponseType(typeof(SatelliteObservationResource), 200)]
    public async Task<IActionResult> Import(ImportSatelliteObservationResource r,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(ImportSatelliteObservationCommandFromResourceAssembler.ToCommandFromResource(HttpContext.GetAuthenticatedUser()!.Id.Value,r),ct),problems,e => Ok(SatelliteObservationResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpPost("latest")]
    [EndpointSummary("Import latest usable satellite observation")]
    [ProducesResponseType(typeof(SatelliteObservationResource), 200)]
    public async Task<IActionResult> Latest(RequestSatelliteObservationImportResource r,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(RequestSatelliteObservationImportCommandFromResourceAssembler.ToCommandFromResource(HttpContext.GetAuthenticatedUser()!.Id.Value,r),ct),problems,e => Ok(SatelliteObservationResourceFromEntityAssembler.ToResourceFromEntity(e)));
}
