using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Application.Internal.QueryServices;

/// <summary>
///     Profile query service.
/// </summary>
/// <param name="profileRepository">The profile repository.</param>
public class ProfileQueryService(IProfileRepository profileRepository) : IProfileQueryService
{
    /// <inheritdoc />
    public async Task<Profile?> Handle(GetProfileByIdQuery query, CancellationToken cancellationToken) =>
        await profileRepository.FindByIdAsNoTrackingAsync(query.ProfileId, cancellationToken);

    /// <inheritdoc />
    public async Task<Profile?> Handle(GetProfileByUserIdQuery query, CancellationToken cancellationToken) =>
        (await profileRepository.ListByUserIdAsync(query.UserId, cancellationToken)).SingleOrDefault();

    /// <inheritdoc />
    public async Task<IEnumerable<Profile>> Handle(GetAllProfilesQuery query, CancellationToken cancellationToken) =>
        await profileRepository.ListAsNoTrackingAsync(cancellationToken);
}
