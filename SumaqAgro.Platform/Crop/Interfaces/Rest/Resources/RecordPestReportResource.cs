using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record RecordPestReportResource(
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long PlotId,
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long ReporterId,
    [param: Required(ErrorMessage="Required")] [param: RegularExpression(@"(?s)^\s*\S.{8,}\S\s*$",ErrorMessage="RegularExpression")] string Description,
    [param: Required(ErrorMessage="Required")] [param: RegularExpression("^(LOW|MEDIUM|HIGH|SEVERE)$",ErrorMessage="RegularExpression")] string Severity);
