using SumaqAgro.Platform.Shared.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for a user in the IAM bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct UserId(long Value) : IEntityId<long>
{
    public static implicit operator long(UserId id) => id.Value;
    public static implicit operator UserId(long value) => new(value);

    public override string ToString() => Value.ToString();
}
