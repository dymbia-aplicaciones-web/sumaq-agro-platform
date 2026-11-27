using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Shared.Domain.Model.Errors;
namespace SumaqAgro.Platform.Certification.Domain.Model.Errors;
public static class CertificationErrors
{
    public static Error For(CertificationError e) => e.ToString().EndsWith("NotFound") ? Error.NotFound("Certification."+e,e.ToString()) : e == CertificationError.InvalidData ? Error.Validation("Certification."+e,e.ToString()) : Error.Conflict("Certification."+e,e.ToString());
}
