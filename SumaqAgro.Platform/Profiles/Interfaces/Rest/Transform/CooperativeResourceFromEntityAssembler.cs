using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class CooperativeResourceFromEntityAssembler
{
    public static CooperativeResource ToResourceFromEntity(Cooperative entity) => new(entity.Id.Value, entity.Ruc, entity.BusinessName, entity.Region, entity.ManagerUserId, entity.InstitutionalEmail, entity.LegalRepresentative, entity.HeadquartersAddress, entity.SwitchboardPhone);
}
