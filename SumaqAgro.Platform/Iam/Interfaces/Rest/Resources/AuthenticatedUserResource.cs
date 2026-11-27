namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Authenticated user resource for the REST API, returned by the token endpoint.
/// </summary>
/// <param name="Id">The user identifier.</param>
/// <param name="Email">The account email.</param>
/// <param name="Roles">The assigned role names.</param>
/// <param name="Token">The signed access token.</param>
/// <param name="FullName">The name taken from the user profile, when present.</param>
public record AuthenticatedUserResource(
    long Id,
    string Email,
    IEnumerable<string> Roles,
    string Token,
    string? FullName)
{
    /// <summary>
    ///     Returns the resource name, so the access token never reaches the logs.
    /// </summary>
    public override string ToString() => nameof(AuthenticatedUserResource);
}
