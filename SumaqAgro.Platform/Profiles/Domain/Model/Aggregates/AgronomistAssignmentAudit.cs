using SumaqAgro.Platform.Shared.Domain.Model.Entities;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;

public partial class AgronomistAssignment : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
