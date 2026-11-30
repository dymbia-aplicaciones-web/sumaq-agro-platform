using Microsoft.Extensions.Localization;
using SumaqAgro.Platform.Iam.Resources;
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
    [param: Required(ErrorMessage = "Required"), EmailAddress(ErrorMessage = "EmailAddress"), StringLength(254, ErrorMessage = "StringLength")]
    string Email,
    [param: Required(ErrorMessage = "Required"), StringLength(72, MinimumLength = 8, ErrorMessage = "PasswordLength")]
    string Password,
    [param: Required(ErrorMessage = "Required"), MinLength(1, ErrorMessage = "RoleCount"), MaxLength(1, ErrorMessage = "RoleCount")]
    string[] Roles,
    [param: Required(ErrorMessage = "Required")]
    ProfileResource Profile) : IValidatableObject
{
    /// <inheritdoc />
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var localizer = validationContext.GetService(typeof(IStringLocalizer<IamMessages>)) as IStringLocalizer<IamMessages>;
        if (Encoding.UTF8.GetByteCount(Password ?? string.Empty) > 72)
            yield return new ValidationResult(localizer?["PasswordBytes"].Value ?? "Use at most 72 UTF-8 bytes.", [nameof(Password)]);

        if (RolesExtensions.ToRole(Roles?.FirstOrDefault()) is null)
            yield return new ValidationResult(localizer?["InvalidRole"].Value ?? "Select a valid role.", [nameof(Roles)]);
    }

    /// <summary>
    ///     Returns the resource name, so the credentials never reach the logs.
    /// </summary>
    public override string ToString() => nameof(SignUpResource);
}
