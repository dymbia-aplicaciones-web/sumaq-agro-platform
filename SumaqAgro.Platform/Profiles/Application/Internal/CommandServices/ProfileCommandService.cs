using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Errors;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Application.Internal.CommandServices;

/// <summary>
///     Profile command service.
/// </summary>
/// <param name="profileRepository">The profile repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public class ProfileCommandService(IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    : IProfileCommandService
{
    /// <inheritdoc />
    public async Task<Result<Profile>> Handle(CreateProfileCommand command, CancellationToken cancellationToken)
    {
        if (await profileRepository.FindByUserIdAsync(command.UserId, cancellationToken) is not null)
            return Result<Profile>.Failure(ProfilesErrors.DuplicateProfile, ProfilesError.DuplicateProfile);
        Profile profile;
        try { profile = new Profile(command); }
        catch (ArgumentException) { return Result<Profile>.Failure(ProfilesErrors.InvalidData, ProfilesError.InvalidData); }
        await profileRepository.AddAsync(profile, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Profile>.Success(profile);
    }

    /// <inheritdoc />
    public async Task<Result<Profile>> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        var profile = await profileRepository.FindByIdAsync(command.ProfileId, cancellationToken);
        if (profile is null)
            return Result<Profile>.Failure(ProfilesErrors.ProfileNotFound, ProfilesError.ProfileNotFound);

        try { profile.Update(command); }
        catch (ArgumentException) { return Result<Profile>.Failure(ProfilesErrors.InvalidData, ProfilesError.InvalidData); }
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Profile>.Success(profile);
    }
}
