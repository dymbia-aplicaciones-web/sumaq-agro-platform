using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for an agronomist invitation in the Profiles bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct AgronomistInvitationId(long Value) : IEntityId<long>
{
    public static implicit operator long(AgronomistInvitationId id) => id.Value;
    public static implicit operator AgronomistInvitationId(long value) => new(value);

    public override string ToString() => Value.ToString();
}
