using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class ProfileResourceFromEntityAssembler
{
    public static ProfileResource ToResourceFromEntity(Profile entity, string? email = null, bool isOwner = false) => new(entity.Id.Value, entity.UserId, entity.FirstName, entity.LastName, entity.Name.FullName,
            isOwner ? email : null, isOwner ? entity.PhoneNumber : null, entity.PhotoUrl,
            entity.PreferredLanguage.ToString().ToUpperInvariant(), isOwner ? entity.Dni : null);
}
