using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record CompleteFieldInspectionResource(
    [param: Required(ErrorMessage="Required")] [param: RegularExpression(@"(?s)^\s*\S.{8,}\S\s*$",ErrorMessage="RegularExpression")] string Findings);
