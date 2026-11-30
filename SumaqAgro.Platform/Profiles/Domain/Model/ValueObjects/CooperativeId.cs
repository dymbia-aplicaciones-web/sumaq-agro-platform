using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for a cooperative in the Profiles bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct CooperativeId(long Value) : IEntityId<long>
{
    public static implicit operator long(CooperativeId id) => id.Value;
    public static implicit operator CooperativeId(long value) => new(value);

    public override string ToString() => Value.ToString();
}
