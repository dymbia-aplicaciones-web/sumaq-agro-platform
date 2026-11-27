namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Member candidate resource for the REST API.
/// </summary>
/// <param name="Dni">The national identity document searched for.</param>
/// <param name="FirstName">The given names of the candidate, when already a member.</param>
/// <param name="LastName">The family names of the candidate, when already a member.</param>
/// <param name="AlreadyMember">Whether the candidate already belongs to the cooperative.</param>
/// <param name="MemberId">The identifier of the existing member, when it exists.</param>
public record MemberCandidateResource(
    string Dni,
    string? FirstName,
    string? LastName,
    bool AlreadyMember,
    long? MemberId);
