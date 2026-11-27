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
[Route("api/v1/satellite-observations")]
[Produces("application/json")]
[Tags("Crop")]
public class SatelliteObservationsController(ISatelliteObservationQueryService queries) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List SatelliteObservations")]
    [ProducesResponseType(typeof(SatelliteObservationResource[]), 200)]
    public async Task<IActionResult> List([FromQuery,BindRequired,Range(1,long.MaxValue)] long plotId,CancellationToken ct) => Ok((await queries.Handle(new GetSatelliteObservationsByPlotIdQuery(plotId),ct)).Select(SatelliteObservationResourceFromEntityAssembler.ToResourceFromEntity));

}
