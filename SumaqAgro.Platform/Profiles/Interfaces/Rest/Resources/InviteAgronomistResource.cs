using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record InviteAgronomistResource(
    [param: Required(ErrorMessage = "Required")] [param: EmailAddress(ErrorMessage = "EmailAddress")] [param: StringLength(150, ErrorMessage = "StringLength")] string Email);
