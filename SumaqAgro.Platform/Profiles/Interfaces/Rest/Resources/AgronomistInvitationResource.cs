namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Agronomist invitation resource for the REST API.
/// </summary>
/// <param name="Id">The identifier of the invitation.</param>
/// <param name="CooperativeId">The cooperative that sent the invitation.</param>
/// <param name="Email">The email address of the invited agronomist.</param>
/// <param name="Status">The state of the invitation.</param>
/// <param name="SentAt">The instant the invitation was sent.</param>
public record AgronomistInvitationResource(
    long Id,
    long CooperativeId,
    string Email,
    string Status,
    DateTime SentAt);
