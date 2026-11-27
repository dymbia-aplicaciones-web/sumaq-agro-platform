using SumaqAgro.Platform.Certification.Resources;
using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;

public sealed record GradePotatoCalibersResource([param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? FirstPercentage,
    [param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? SecondPercentage,
    [param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? ThirdPercentage,
    [param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? PestDamagePercentage);
