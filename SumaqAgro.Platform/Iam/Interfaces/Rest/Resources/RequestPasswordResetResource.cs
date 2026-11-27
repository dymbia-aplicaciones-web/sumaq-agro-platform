using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Request password reset resource for the REST API.
/// </summary>
/// <param name="Email">The email of the account to recover.</param>
public record RequestPasswordResetResource(
    [property: Required, EmailAddress, StringLength(254)]
    string Email)
{
    /// <summary>
    ///     Returns the resource name, so the email never reaches the logs.
    /// </summary>
    public override string ToString() => nameof(RequestPasswordResetResource);
}
