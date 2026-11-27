using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Names required to create the initial profile of a new account.
/// </summary>
/// <param name="FirstName">The given names of the account owner.</param>
/// <param name="LastName">The family names of the account owner.</param>
public record ProfileResource(
    [property: Required, StringLength(100)] string FirstName,
    [property: Required, StringLength(100)] string LastName);
