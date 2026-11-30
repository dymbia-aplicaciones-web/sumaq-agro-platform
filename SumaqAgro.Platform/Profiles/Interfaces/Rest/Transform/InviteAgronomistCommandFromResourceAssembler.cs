using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class InviteAgronomistCommandFromResourceAssembler
{
    public static InviteAgronomistCommand ToCommandFromResource(long id, long directorId, InviteAgronomistResource resource) => new(id, resource.Email, directorId);
}
