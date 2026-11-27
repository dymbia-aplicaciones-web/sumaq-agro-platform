using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record UpdateProfileResource(
    [param: Required(ErrorMessage = "Required")] [param: StringLength(100, ErrorMessage = "StringLength")] string FirstName,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(100, ErrorMessage = "StringLength")] string LastName,
    [param: StringLength(15, ErrorMessage = "StringLength")] string? PhoneNumber,
    [param: StringLength(255, ErrorMessage = "StringLength")] string? PhotoUrl,
    [param: RegularExpression("(?i)^(ES|EN)$", ErrorMessage = "RegularExpression")] string? PreferredLanguage,
    [param: RegularExpression("^([0-9]{8}|)$", ErrorMessage = "RegularExpression")] string? Dni = null);
