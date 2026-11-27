using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class GradePotatoCalibersCommandFromResourceAssembler
{
    public static GradePotatoCalibersCommand ToCommandFromResource(long id, GradePotatoCalibersResource resource) => new(id, new(resource.FirstPercentage!.Value, resource.SecondPercentage!.Value, resource.ThirdPercentage!.Value, resource.PestDamagePercentage!.Value));
}
