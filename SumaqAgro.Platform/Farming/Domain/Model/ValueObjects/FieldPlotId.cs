using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
public readonly record struct FieldPlotId(long Value) : IEntityId<long>
{
    public static implicit operator long(FieldPlotId id) => id.Value;
    public static implicit operator FieldPlotId(long value) => new(value);
}
