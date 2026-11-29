using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SumaqAgro.Platform.Crop.Application.QueryServices;
using SumaqAgro.Platform.Crop.Domain.Model.Queries;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails;

namespace SumaqAgro.Platform.Crop.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/satellite-observations/{observationId:long}/imagery")]
[Tags("Crop")]
public sealed class SatelliteRastersController(ISatelliteRasterQueryService queries, ProblemDetailsFactory problems)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(SatelliteRasterMetadata), 200)]
    public async Task<IActionResult> Metadata(long observationId,
        [FromQuery, BindRequired, Range(1, long.MaxValue)] long plotId, CancellationToken ct) =>
        CropActionResultAssembler.ToActionResultFromResult(this,
            await queries.Handle(Capture(observationId, plotId), ct), problems, data => Ok(data));

    [HttpGet("{index}/{zoom}/{x}/{y}")]
    [ProducesResponseType(typeof(FileContentResult), 200, "image/png")]
    public async Task<IActionResult> Tile(long observationId,
        [FromQuery, BindRequired, Range(1, long.MaxValue)] long plotId,
        string index, int zoom, int x, int y, CancellationToken ct) =>
        CropActionResultAssembler.ToActionResultFromResult(this,
            await queries.Handle(new GetSatelliteTileQuery(Capture(observationId, plotId), index, zoom, x, y), ct),
            problems, bytes =>
            {
                Response.Headers.CacheControl = "no-store";
                Response.Headers.XContentTypeOptions = "nosniff";
                return File(bytes, "image/png");
            });

    private GetSatelliteImageryQuery Capture(long observationId, long plotId) =>
        new(observationId, plotId, HttpContext.GetAuthenticatedUser()!.Id.Value);
}
