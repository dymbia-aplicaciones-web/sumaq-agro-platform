using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class CooperativeMemberResourceFromEntityAssembler
{
    public static CooperativeMemberResource ToResourceFromEntity(CooperativeMember entity) => new(entity.Id.Value, entity.CooperativeId.Value, entity.Dni, entity.FirstName, entity.LastName, entity.Name.FullName, entity.Community, entity.JoinedAt, entity.Active, entity.UserId);
}
