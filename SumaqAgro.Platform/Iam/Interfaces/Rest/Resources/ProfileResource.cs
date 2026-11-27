using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Names required to create the initial profile of a new account.
/// </summary>
/// <param name="FirstName">The given names of the account owner.</param>
/// <param name="LastName">The family names of the account owner.</param>
public record ProfileResource(
    [param: Required(ErrorMessage = "Required"), StringLength(100, ErrorMessage = "StringLength")] string FirstName,
    [param: Required(ErrorMessage = "Required"), StringLength(100, ErrorMessage = "StringLength")] string LastName);
