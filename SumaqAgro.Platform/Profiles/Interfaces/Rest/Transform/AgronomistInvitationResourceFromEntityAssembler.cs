using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class AgronomistInvitationResourceFromEntityAssembler
{
    public static AgronomistInvitationResource ToResourceFromEntity(AgronomistInvitation entity) => new(entity.Id.Value, entity.CooperativeId.Value, entity.Email, entity.Status.ToString().ToUpperInvariant(), entity.SentAt, entity.AgronomistUserId);
}
