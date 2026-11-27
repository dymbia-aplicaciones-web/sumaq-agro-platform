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
[Route("api/v1/regional-bulletins")]
[Produces("application/json")]
[Tags("Crop")]
public class RegionalBulletinsController(IRegionalBulletinQueryService queries, IRegionalBulletinCommandService commands, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("PublishRegionalBulletin")]
    [ProducesResponseType(typeof(RegionalBulletinResource),201)]
    public async Task<IActionResult> Create(PublishRegionalBulletinResource r,CancellationToken ct) => CropActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(PublishRegionalBulletinCommandFromResourceAssembler.ToCommandFromResource(r),ct),problems,e => StatusCode(201,RegionalBulletinResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpGet]
    [EndpointSummary("List RegionalBulletins")]
    [ProducesResponseType(typeof(RegionalBulletinResource[]), 200)]
    public async Task<IActionResult> List([FromQuery,BindRequired,Required] string region,CancellationToken ct) => Ok((await queries.Handle(new GetRegionalBulletinsByRegionQuery(region.Trim()),ct)).Select(RegionalBulletinResourceFromEntityAssembler.ToResourceFromEntity));

}
