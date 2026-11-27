using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
///     Invite agronomist resource for the REST API.
/// </summary>
/// <param name="Email">The email address of the invited agronomist.</param>
public record InviteAgronomistResource(
    [property: Required, EmailAddress, StringLength(255)] string Email);
