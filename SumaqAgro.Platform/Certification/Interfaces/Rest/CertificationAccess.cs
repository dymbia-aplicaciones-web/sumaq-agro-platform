using SumaqAgro.Platform.Certification.Application.QueryServices;
using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Queries;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest;

public sealed class CertificationAccess(IHarvestCertificationQueryService queries, IExternalProfilesService profiles, IExternalFarmingService fields)
{
    public Task<bool> Directs(User? principal, long cooperativeId, CancellationToken ct) => principal is not null && cooperativeId > 0 && principal.HasRole(ERoles.CooperativeDirector) ? profiles.ManagesCooperative(principal.Id.Value, cooperativeId, ct) : Task.FromResult(false);
    public async Task<bool> PlotBelongsToMember(long cooperativeId, long memberId, long plotId, CancellationToken ct)
    {
        var owner = await fields.FetchOwnerUserIdByPlotId(plotId, ct);
        return owner is > 0 && owner == await profiles.FetchUserIdOfActiveMember(cooperativeId, memberId, ct);
    }
    public Task<IReadOnlyCollection<long>> MemberIds(User? principal, long cooperativeId, CancellationToken ct) => principal is not null && principal.HasRole(ERoles.Farmer) ? profiles.FetchActiveMemberIds(principal.Id.Value, cooperativeId, ct) : Task.FromResult<IReadOnlyCollection<long>>([]);
    public async Task<bool> CanRead(User? principal, HarvestBatch batch, CancellationToken ct) => await Directs(principal, batch.CooperativeId, ct) || (await MemberIds(principal, batch.CooperativeId, ct)).Contains(batch.MemberId);
    public async Task<bool> CanReadBatch(User? principal, long batchId, CancellationToken ct) => await queries.Handle(new GetHarvestBatchByIdQuery(batchId), ct) is { } batch && await CanRead(principal, batch, ct);
    public async Task<bool> ManagesBatch(User? principal, long batchId, CancellationToken ct) => await queries.Handle(new GetHarvestBatchByIdQuery(batchId), ct) is { } batch && await Directs(principal, batch.CooperativeId, ct);
}
