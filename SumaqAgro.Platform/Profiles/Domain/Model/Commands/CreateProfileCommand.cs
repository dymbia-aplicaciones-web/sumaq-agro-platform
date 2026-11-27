namespace SumaqAgro.Platform.Profiles.Domain.Model.Commands;

/// <summary>
///     Command to create the initial profile of a brand new account.
/// </summary>
/// <param name="UserId">The IAM account that owns the profile.</param>
/// <param name="FirstName">The given names.</param>
/// <param name="LastName">The family names.</param>
public record CreateProfileCommand(long UserId, string FirstName, string LastName);
