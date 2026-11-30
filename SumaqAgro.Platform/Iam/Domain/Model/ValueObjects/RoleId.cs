using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for a role in the IAM bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct RoleId(long Value) : IEntityId<long>
{
    public static implicit operator long(RoleId id) => id.Value;
    public static implicit operator RoleId(long value) => new(value);

    public override string ToString() => Value.ToString();
}
