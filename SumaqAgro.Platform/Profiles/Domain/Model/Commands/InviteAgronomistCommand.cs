namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to invite an agronomist to create an account for a cooperative.
/// </summary>
/// <param name="CooperativeId">The cooperative that sends the invitation.</param>
/// <param name="Email">The email address of the invited agronomist.</param>
public record InviteAgronomistCommand(long CooperativeId, string Email);
