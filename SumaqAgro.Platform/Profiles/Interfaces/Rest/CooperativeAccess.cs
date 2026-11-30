using Microsoft.AspNetCore.Http;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest;
public class CooperativeAccess(ICooperativeQueryService cooperatives, IAgronomistAssignmentQueryService assignments)
{
    public async Task<bool> Manages(HttpContext context, long id, CancellationToken ct) =>
        context.GetAuthenticatedUser() is { } caller && (await cooperatives.Handle(new GetCooperativeByIdQuery(id), ct))?.ManagerUserId == caller.Id.Value;
    public async Task<bool> ManagesAssignment(HttpContext context, long id, CancellationToken ct) =>
        await assignments.Handle(new GetAgronomistAssignmentByIdQuery(id), ct) is { } assignment && await Manages(context, assignment.CooperativeId, ct);
}
