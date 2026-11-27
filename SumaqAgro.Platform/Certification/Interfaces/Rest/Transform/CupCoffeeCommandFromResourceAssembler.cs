using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Transform;

public static class CupCoffeeCommandFromResourceAssembler
{
    public static CupCoffeeCommand ToCommandFromResource(long id, CupCoffeeResource resource) => new(id, new(resource.Aroma!.Value, resource.Flavor!.Value, resource.Acidity!.Value, resource.Body!.Value, resource.TotalScore!.Value), resource.FermentDefect);
}
