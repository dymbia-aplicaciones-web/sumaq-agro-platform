using SumaqAgro.Platform.Certification.Resources;
using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;

public sealed record ExtractRepresentativeSampleResource([param: Required(ErrorMessage = "Required"), StringLength(40, ErrorMessage = "StringLength")] string SampleIdentifier,
    [param: Required(ErrorMessage = "Required")] decimal? SampleWeightKg);
