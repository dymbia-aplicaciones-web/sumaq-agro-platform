using SumaqAgro.Platform.Shared.Domain.Model.Entities;

namespace SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;

public partial class Cooperative : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
