using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
public readonly record struct CropCampaignId(long Value) : IEntityId<long>
{
    public static implicit operator long(CropCampaignId id) => id.Value;
    public static implicit operator CropCampaignId(long value) => new(value);
}
