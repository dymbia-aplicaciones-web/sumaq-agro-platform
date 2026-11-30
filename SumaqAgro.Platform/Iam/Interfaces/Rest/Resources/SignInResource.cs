using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Sign-in resource for the REST API.
/// </summary>
/// <param name="Email">The email used to sign in.</param>
/// <param name="Password">The raw password.</param>
public record SignInResource(
    [param: Required(ErrorMessage = "Required"), EmailAddress(ErrorMessage = "EmailAddress"), StringLength(254, ErrorMessage = "StringLength")]
    string Email,
    [param: Required(ErrorMessage = "Required")]
    string Password)
{
    /// <summary>
    ///     Returns the resource name, so the credentials never reach the logs.
    /// </summary>
    public override string ToString() => nameof(SignInResource);
}
