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
[Route("api/v1/technical-prescriptions/{technicalPrescriptionId:long}/application")]
[Produces("application/json")]
[Tags("Crop")]
public class TechnicalPrescriptionApplicationsController(ITechnicalPrescriptionCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Register prescription application")]
    [ProducesResponseType(typeof(TechnicalPrescriptionResource), 200)]
    public async Task<IActionResult> Apply(long technicalPrescriptionId,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(new RegisterTechnicalPrescriptionApplicationCommand(technicalPrescriptionId),ct),problems,e => Ok(TechnicalPrescriptionResourceFromEntityAssembler.ToResourceFromEntity(e)));
}
