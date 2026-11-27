using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
public static class AgronomistAssignmentResourceFromEntityAssembler
{
    public static AgronomistAssignmentResource ToResourceFromEntity(AgronomistAssignment entity) => new(entity.Id.Value, entity.CooperativeId, entity.AgronomistUserId, entity.PlotId, entity.ProducerUserId, entity.AssignedAt, entity.Active, entity.Active ? "ACTIVE" : "INACTIVE", entity.History.Select(h => new AssignmentHistoryEntryResource(h.AgronomistUserId, h.AssignedAt, h.EndedAt)));
}
