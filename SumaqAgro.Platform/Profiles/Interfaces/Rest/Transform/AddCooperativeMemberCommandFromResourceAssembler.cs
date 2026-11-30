using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class AddCooperativeMemberCommandFromResourceAssembler
{
    public static AddCooperativeMemberCommand ToCommandFromResource(long id, long directorId, AddCooperativeMemberResource resource) => new(id, new Domain.Model.ValueObjects.Dni(resource.Dni), resource.FirstName, resource.LastName, resource.Community, resource.JoinedAt, resource.UserId, string.IsNullOrWhiteSpace(resource.Email) ? null : resource.Email, directorId);
}
