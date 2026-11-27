using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for a cooperative member in the Profiles bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct CooperativeMemberId(long Value) : IEntityId<long>
{
    public static implicit operator long(CooperativeMemberId id) => id.Value;
    public static implicit operator CooperativeMemberId(long value) => new(value);

    public override string ToString() => Value.ToString();
}
