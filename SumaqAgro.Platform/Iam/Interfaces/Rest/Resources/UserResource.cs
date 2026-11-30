namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     User resource for the REST API, returned after registration.
/// </summary>
/// <param name="Id">The generated user identifier.</param>
/// <param name="Email">The account email.</param>
/// <param name="Roles">The assigned role names.</param>
public record UserResource(long Id, string Email, IEnumerable<string> Roles);
