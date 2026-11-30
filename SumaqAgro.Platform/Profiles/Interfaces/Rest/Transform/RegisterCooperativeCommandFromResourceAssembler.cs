using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class RegisterCooperativeCommandFromResourceAssembler
{
    public static RegisterCooperativeCommand ToCommandFromResource(RegisterCooperativeResource resource) => new(new Domain.Model.ValueObjects.Ruc(resource.Ruc), resource.BusinessName, resource.Region, resource.ManagerUserId, resource.InstitutionalEmail, resource.LegalRepresentative, resource.HeadquartersAddress, resource.SwitchboardPhone);
}
