using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class LinkCooperativeMemberAccountCommandFromResourceAssembler
{
    public static LinkCooperativeMemberAccountCommand ToCommandFromResource(long id, long directorId, long memberId, LinkCooperativeMemberAccountResource resource) => new(id, memberId, resource.Email, directorId);
}
