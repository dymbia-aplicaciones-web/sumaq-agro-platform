using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using SumaqAgro.Platform.Certification.Application.CommandServices;
using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Domain.Model.Queries;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using AuthorizeAttribute = SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes.AuthorizeAttribute;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest;
[ApiController, Authorize, Produces("application/json"), Tags("Certification")]
[Route("api/v1/harvest-batches")]
public sealed class HarvestBatchesController(IHarvestBatchCommandService commands,IHarvestCertificationQueryService queries,CertificationAccess access,ProblemDetailsFactory problems) : ControllerBase
{
    [HttpGet, EndpointSummary("Get harvest batches with their certificates")]
    [ProducesResponseType<BatchEntryResource[]>(200)]
    public async Task<IActionResult> List([FromQuery,BindRequired] long cooperativeId,CancellationToken ct)
    {
        if(cooperativeId <= 0) return BadRequest();
        var user=HttpContext.GetAuthenticatedUser();
        if(user is null) return Unauthorized();
        IEnumerable<Domain.Model.Aggregates.HarvestBatch> batches;
        if(await access.Directs(user,cooperativeId,ct)) batches=await queries.Handle(new GetAllHarvestBatchesByCooperativeIdQuery(cooperativeId),ct);
        else
        {
            var ids=await access.MemberIds(user,cooperativeId,ct);
            if(ids.Count == 0) return StatusCode(403);
            batches=await queries.Handle(new GetAllHarvestBatchesByCooperativeIdAndMemberIdsQuery(cooperativeId,ids),ct);
        }
        var entries=new List<BatchEntryResource>();
        foreach(var batch in batches)
        {
            var certificate=await queries.Handle(new GetQualityCertificateByHarvestBatchIdQuery(batch.Id),ct);
            entries.Add(new(HarvestBatchResourceFromEntityAssembler.ToResourceFromEntity(batch),certificate is null ? null : QualityCertificateResourceFromEntityAssembler.ToResourceFromEntity(certificate)));
        }
        return Ok(entries);
    }
    [HttpPost, EndpointSummary("Register a harvest batch")]
    [ProducesResponseType<HarvestBatchResource>(201)]
    public async Task<IActionResult> Register(RegisterHarvestBatchResource resource,CancellationToken ct)
    {
        if(!await access.Directs(HttpContext.GetAuthenticatedUser(),resource.CooperativeId,ct)) return StatusCode(403);
        if(!await access.PlotBelongsToMember(resource.CooperativeId,resource.MemberId,resource.PlotId,ct)) return CertificationActionResultAssembler.Error(this,CertificationError.PlotNotOwnedByMember,problems);
        return CertificationActionResultAssembler.ToActionResultFromResult(this,await commands.Handle(RegisterHarvestBatchCommandFromResourceAssembler.ToCommandFromResource(resource),ct),problems,b => StatusCode(201,HarvestBatchResourceFromEntityAssembler.ToResourceFromEntity(b)));
    }
    [HttpGet("{harvestBatchId:long}"), EndpointSummary("Get a harvest batch")]
    [ProducesResponseType<HarvestBatchResource>(200)]
    public async Task<IActionResult> Get(long harvestBatchId,CancellationToken ct)
    {
        var batch=await queries.Handle(new GetHarvestBatchByIdQuery(harvestBatchId),ct);
        return batch is not null && await access.CanRead(HttpContext.GetAuthenticatedUser(),batch,ct) ? Ok(HarvestBatchResourceFromEntityAssembler.ToResourceFromEntity(batch)) : CertificationActionResultAssembler.Error(this,CertificationError.HarvestBatchNotFound,problems);
    }
}
