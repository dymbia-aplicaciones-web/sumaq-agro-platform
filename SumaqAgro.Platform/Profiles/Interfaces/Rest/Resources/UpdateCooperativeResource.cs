using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;

public record UpdateCooperativeResource(
    [param: Required(ErrorMessage = "Required")] [param: RegularExpression("^[0-9]{11}$", ErrorMessage = "RegularExpression")] string Ruc,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(150, ErrorMessage = "StringLength")] string BusinessName,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(100, ErrorMessage = "StringLength")] string Region,
    [param: Required(ErrorMessage = "Required")] [param: EmailAddress(ErrorMessage = "EmailAddress")] [param: StringLength(150, ErrorMessage = "StringLength")] string InstitutionalEmail,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(150, ErrorMessage = "StringLength")] string LegalRepresentative,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(255, ErrorMessage = "StringLength")] string HeadquartersAddress,
    [param: Required(ErrorMessage = "Required")] [param: StringLength(15, ErrorMessage = "StringLength")] string SwitchboardPhone);
