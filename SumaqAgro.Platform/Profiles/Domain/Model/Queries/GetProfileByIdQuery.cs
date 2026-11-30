namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get a profile by its identifier.
/// </summary>
/// <param name="ProfileId">The identifier of the profile to find.</param>
public record GetProfileByIdQuery(long ProfileId);
