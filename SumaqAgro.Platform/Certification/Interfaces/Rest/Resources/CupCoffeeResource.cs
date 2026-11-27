using SumaqAgro.Platform.Certification.Resources;
using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;

public sealed record CupCoffeeResource([param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? Aroma,
    [param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? Flavor, [param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? Acidity,
    [param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? Body, [param: Required(ErrorMessage = "Required"), Range(0, 100, ErrorMessage = "Range")] decimal? TotalScore,
    bool FermentDefect);
