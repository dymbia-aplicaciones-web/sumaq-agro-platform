using SumaqAgro.Platform.Certification.Resources;
using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;

public sealed record WeighHarvestBatchResource([param: Required(ErrorMessage = "Required"), Range(typeof(decimal), "0", "999999999.999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal? GrossWeightKg,
    [param: Required(ErrorMessage = "Required"), Range(typeof(decimal), "0", "999999999.999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal? TareKg);
