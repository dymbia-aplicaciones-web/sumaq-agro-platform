using SumaqAgro.Platform.Shared.Domain.Model.Entities;

namespace SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;

public partial class Subscription : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
