using System.ComponentModel.DataAnnotations;
using System.Text;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Sign-up resource for the REST API, carrying the account and its initial profile.
/// </summary>
/// <param name="Email">The email used to sign in.</param>
/// <param name="Password">The raw password.</param>
/// <param name="Roles">The single role requested during registration.</param>
/// <param name="Profile">The initial profile data.</param>
public record SignUpResource(
    [property: Required, EmailAddress, StringLength(254)]
    string Email,
    [property: Required, StringLength(72, MinimumLength = 8)]
    string Password,
    [property: Required, MinLength(1), MaxLength(1)]
    string[] Roles,
    [property: Required]
    ProfileResource Profile) : IValidatableObject
{
    /// <inheritdoc />
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Encoding.UTF8.GetByteCount(Password) > 72)
            yield return new ValidationResult("Use at most 72 UTF-8 bytes.", [nameof(Password)]);

        if (RolesExtensions.ToRole(Roles.FirstOrDefault()) is null)
            yield return new ValidationResult("Select a valid role.", [nameof(Roles)]);
    }

    /// <summary>
    ///     Returns the resource name, so the credentials never reach the logs.
    /// </summary>
    public override string ToString() => nameof(SignUpResource);
}
