using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to add a producer to a cooperative.
/// </summary>
/// <param name="CooperativeId">The cooperative that gains the member.</param>
/// <param name="Dni">The national identity document of the member.</param>
/// <param name="FirstName">The given names of the member.</param>
/// <param name="LastName">The family names of the member.</param>
/// <param name="Community">The community the member farms in.</param>
/// <param name="JoinedAt">The day the member joined, defaulting to today.</param>
/// <param name="UserId">The IAM account linked to the member, when it exists.</param>
public record AddCooperativeMemberCommand(
    long CooperativeId,
    Dni Dni,
    string FirstName,
    string LastName,
    string Community,
    DateOnly? JoinedAt,
    long? UserId = null);
