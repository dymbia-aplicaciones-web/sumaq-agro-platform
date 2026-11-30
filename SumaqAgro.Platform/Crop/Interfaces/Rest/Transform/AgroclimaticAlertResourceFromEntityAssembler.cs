using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class AgroclimaticAlertResourceFromEntityAssembler
{
    public static AgroclimaticAlertResource ToResourceFromEntity(AgroclimaticAlert e) => new(e.Id,e.Title,e.Description,e.Severity,e.Region,e.IssuedAt,e.Source);
}
