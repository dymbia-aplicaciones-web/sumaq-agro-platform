using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for a profile in the Profiles bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct ProfileId(long Value) : IEntityId<long>
{
    public static implicit operator long(ProfileId id) => id.Value;
    public static implicit operator ProfileId(long value) => new(value);

    public override string ToString() => Value.ToString();
}
