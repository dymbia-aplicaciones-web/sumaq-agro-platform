using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
public class RegionalBulletin : AggregateRoot
{
    private RegionalBulletin() { }
    public RegionalBulletin(long agronomistId, string region, string title, string? content, DateTimeOffset publishedAt)
    {
        if (agronomistId <= 0) throw new ArgumentException("Agronomist id must be positive.");
        ArgumentException.ThrowIfNullOrWhiteSpace(region); ArgumentException.ThrowIfNullOrWhiteSpace(title);
        AgronomistId=agronomistId; Region=region.Trim(); Title=title.Trim(); Content=content; PublishedAt=publishedAt.ToUniversalTime();
    }

    public long Id { get; private set; }
    public long AgronomistId { get; private set; }
    public string Region { get; private set; } = "";
    public string Title { get; private set; } = "";
    public string? Content { get; private set; }
    public DateTimeOffset PublishedAt { get; private set; }
}
