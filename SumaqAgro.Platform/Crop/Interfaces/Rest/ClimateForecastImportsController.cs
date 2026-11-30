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
[Route("api/v1/climate-forecasts/imports")]
[Produces("application/json")]
[Tags("Crop")]
public class ClimateForecastImportsController(IClimateForecastCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Import daily weather forecast and derive alerts")]
    [ProducesResponseType(typeof(ClimateForecastResource[]), 200)]
    public async Task<IActionResult> Import(ImportClimateForecastResource r,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(ImportClimateForecastCommandFromResourceAssembler.ToCommandFromResource(HttpContext.GetAuthenticatedUser()!.Id.Value,r),ct),problems,forecasts => Ok(forecasts.Select(ClimateForecastResourceFromEntityAssembler.ToResourceFromEntity)));
}
