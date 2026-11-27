using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class UpdateCooperativeCommandFromResourceAssembler
{
    public static UpdateCooperativeCommand ToCommandFromResource(long id, UpdateCooperativeResource resource) => new(id, new Domain.Model.ValueObjects.Ruc(resource.Ruc), resource.BusinessName, resource.Region, resource.InstitutionalEmail, resource.LegalRepresentative, resource.HeadquartersAddress, resource.SwitchboardPhone);
}
