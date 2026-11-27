using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Reset password resource for the REST API.
/// </summary>
/// <param name="Token">The single use recovery token sent by email.</param>
/// <param name="NewPassword">The new raw password.</param>
public record ResetPasswordResource(
    [param: Required(ErrorMessage = "Required"), StringLength(43, ErrorMessage = "StringLength")]
    string Token,
    [param: Required(ErrorMessage = "Required"), StringLength(72, ErrorMessage = "StringLength")]
    string NewPassword)
{
    /// <summary>
    ///     Returns the resource name, so the token and the password never reach the logs.
    /// </summary>
    public override string ToString() => nameof(ResetPasswordResource);
}
