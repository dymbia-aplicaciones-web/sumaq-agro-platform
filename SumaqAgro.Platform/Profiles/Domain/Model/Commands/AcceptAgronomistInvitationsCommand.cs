namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to accept every pending invitation sent to an email address.
/// </summary>
/// <param name="Email">The email address of the agronomist that created the account.</param>
public record AcceptAgronomistInvitationsCommand(string Email);
