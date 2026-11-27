using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Profiles.Interfaces.Acl;

namespace SumaqAgro.Platform.Profiles.Application.Acl;

/// <summary>
///     Facade of the Profiles context.
/// </summary>
/// <param name="profileRepository">The profile repository.</param>
/// <param name="profileQueryService">The profile query service.</param>
/// <param name="cooperativeRepository">The cooperative repository.</param>
public class ProfilesContextFacade(
    IProfileRepository profileRepository,
    IProfileQueryService profileQueryService,
    ICooperativeRepository cooperativeRepository,
    ICooperativeCommandService cooperativeCommandService)
    : IProfilesContextFacade
{
    public async Task AcceptAgronomistInvitations(long userId, string email, CancellationToken cancellationToken)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(email)) return;
        var result = await cooperativeCommandService.Handle(new AcceptAgronomistInvitationsCommand(email), cancellationToken);
        if (result.IsFailure) throw new InvalidOperationException(result.Message);
    }

    /// <inheritdoc />
    public Task<bool> MemberBelongsAsync(long cooperativeId, long memberId, CancellationToken cancellationToken) =>
        cooperativeRepository.MemberBelongsAsync(cooperativeId, memberId, cancellationToken);

    /// <inheritdoc />
    public void CreateInitialProfile(long userId, string firstName, string lastName)
    {
        // The profile is added to the change tracker and saved with the registration transaction
        profileRepository
            .AddAsync(new Domain.Model.Aggregates.Profile(new CreateProfileCommand(userId, firstName, lastName)))
            .GetAwaiter()
            .GetResult();
    }

    /// <inheritdoc />
    public async Task<string?> FetchFullNameByUserId(long userId, CancellationToken cancellationToken)
    {
        var profile = await profileQueryService.Handle(new GetProfileByUserIdQuery(userId), cancellationToken);
        return profile?.Name.FullName;
    }
}
