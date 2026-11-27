using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class RegionalBulletinResourceFromEntityAssembler
{
    public static RegionalBulletinResource ToResourceFromEntity(RegionalBulletin e) => new(e.Id,e.AgronomistId,e.Region,e.Title,e.Content,e.PublishedAt);
}
