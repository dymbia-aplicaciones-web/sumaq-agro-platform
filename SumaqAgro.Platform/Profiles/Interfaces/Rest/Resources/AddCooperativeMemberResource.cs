using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record AddCooperativeMemberResource(
    [param: Required(ErrorMessage = "Required")] [param: RegularExpression("^[0-9]{8}$", ErrorMessage = "RegularExpression")] string Dni,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(100, ErrorMessage = "StringLength")] string FirstName,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(100, ErrorMessage = "StringLength")] string LastName,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(100, ErrorMessage = "StringLength")] string Community,
    DateOnly? JoinedAt = null,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long? UserId = null,
    [param: EmailAddress(ErrorMessage = "EmailAddress")] [param: StringLength(150, ErrorMessage = "StringLength")] string? Email = null);
