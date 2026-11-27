using SumaqAgro.Platform.Certification.Resources;
using System.ComponentModel.DataAnnotations;

namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;

public sealed record IssueQualityCertificateResource([param: Required(ErrorMessage = "Required"), StringLength(40, ErrorMessage = "StringLength")] string CertificateNumber,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long HarvestBatchId, [param: Range(1, long.MaxValue, ErrorMessage = "Range")] long IssuedByUserId);
