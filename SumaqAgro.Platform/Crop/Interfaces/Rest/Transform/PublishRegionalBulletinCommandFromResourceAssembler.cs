using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class PublishRegionalBulletinCommandFromResourceAssembler
{
    public static PublishRegionalBulletinCommand ToCommandFromResource(PublishRegionalBulletinResource r) => new(r.AgronomistId,r.Region,r.Title,r.Content);
}
