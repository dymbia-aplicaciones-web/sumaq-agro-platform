using SumaqAgro.Platform.Certification.Resources;
using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;

public sealed record RegisterHarvestBatchResource([param: Required(ErrorMessage = "Required"), StringLength(40, ErrorMessage = "StringLength")] string BatchCode,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long CooperativeId, [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long MemberId,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long PlotId,
    [param: Required(ErrorMessage = "Required"), RegularExpression(@"(?i)^\s*(ANDEAN_POTATO|SPECIALTY_COFFEE)\s*$", ErrorMessage = "RegularExpression")] string CropType,
    [param: Required(ErrorMessage = "Required")] DateOnly? HarvestedOn);
