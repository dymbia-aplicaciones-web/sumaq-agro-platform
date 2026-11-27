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
[Route("api/v1/crop-campaigns")]
[Produces("application/json")]
[Tags("Farming")]
public class CropCampaignsController(ICropCampaignCommandService commands, ICropCampaignQueryService queries, ProblemDetailsFactory problems) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Start a crop campaign")]
    [ProducesResponseType(typeof(CropCampaignResource),201)]
    public async Task<IActionResult> Start(StartCropCampaignResource r,CancellationToken ct) => FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(StartCropCampaignCommandFromResourceAssembler.ToCommandFromResource(r),ct), problems, e => StatusCode(201, CropCampaignResourceFromEntityAssembler.ToResourceFromEntity(e)));
    [HttpGet("{cropCampaignId:long}")]
    [EndpointSummary("Get a crop campaign")]
    [ProducesResponseType(typeof(CropCampaignResource), 200)]
    public async Task<IActionResult> Get(long cropCampaignId,CancellationToken ct)
    {
        var e = await queries.Handle(new GetCropCampaignByIdQuery(cropCampaignId),ct);
        return e is null ? FarmingActionResultAssembler.Error(this,FarmingError.CampaignNotFound,problems) : Ok(CropCampaignResourceFromEntityAssembler.ToResourceFromEntity(e));
    }
    [HttpPatch("{cropCampaignId:long}")]
    [EndpointSummary("Update a crop campaign")]
    [ProducesResponseType(typeof(CropCampaignResource), 200)]
    public async Task<IActionResult> Update(long cropCampaignId,UpdateCropCampaignResource r,CancellationToken ct)
    {
        if (r.CropType is null && r.SeedVariety is null && r.SowingDate is null) return FarmingActionResultAssembler.Error(this,FarmingError.InvalidData,problems);
        return FarmingActionResultAssembler.ToActionResultFromResult(this, await commands.Handle(UpdateCropCampaignCommandFromResourceAssembler.ToCommandFromResource(cropCampaignId,r),ct), problems, e => StatusCode(200, CropCampaignResourceFromEntityAssembler.ToResourceFromEntity(e)));
    }
}
