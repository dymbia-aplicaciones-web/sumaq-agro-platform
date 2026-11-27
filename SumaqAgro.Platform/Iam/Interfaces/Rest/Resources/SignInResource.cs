using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Sign-in resource for the REST API.
/// </summary>
/// <param name="Email">The email used to sign in.</param>
/// <param name="Password">The raw password.</param>
public record SignInResource(
    [property: Required, EmailAddress, StringLength(254)]
    string Email,
    [property: Required]
    string Password)
{
    /// <summary>
    ///     Returns the resource name, so the credentials never reach the logs.
    /// </summary>
    public override string ToString() => nameof(SignInResource);
}
