using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Application.Internal.QueryServices;

/// <summary>
///     Cooperative query service.
/// </summary>
/// <param name="cooperativeRepository">The cooperative repository.</param>
public class CooperativeQueryService(ICooperativeRepository cooperativeRepository) : ICooperativeQueryService
{
    /// <inheritdoc />
    public async Task<Cooperative?> Handle(GetCooperativeByIdQuery query, CancellationToken cancellationToken) =>
        await cooperativeRepository.FindByIdAsNoTrackingAsync(query.CooperativeId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<Cooperative>> Handle(GetAllCooperativesQuery query,
        CancellationToken cancellationToken) =>
        await cooperativeRepository.ListAsNoTrackingAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<Cooperative>> Handle(GetCooperativesByManagerUserIdQuery query,
        CancellationToken cancellationToken) =>
        await cooperativeRepository.FindByManagerUserIdAsync(query.ManagerUserId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<CooperativeMember>> Handle(GetCooperativeMembersByCooperativeIdQuery query,
        CancellationToken cancellationToken) =>
        await cooperativeRepository.FindMembersByCooperativeIdAsync(query.CooperativeId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<CooperativeMember>> Handle(GetCooperativeMembersByUserIdQuery query,
        CancellationToken cancellationToken) =>
        await cooperativeRepository.FindMembersByUserIdAsync(query.UserId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistInvitation>> FindInvitationsByCooperativeIdAsync(long cooperativeId,
        CancellationToken cancellationToken) =>
        await cooperativeRepository.FindInvitationsByCooperativeIdAsync(cooperativeId, cancellationToken);

    /// <inheritdoc />
    public async Task<CooperativeMember?> FindMemberByDniAsync(long cooperativeId, string dni,
        CancellationToken cancellationToken) =>
        await cooperativeRepository.FindMemberByDniAsync(cooperativeId, dni, cancellationToken);
}
