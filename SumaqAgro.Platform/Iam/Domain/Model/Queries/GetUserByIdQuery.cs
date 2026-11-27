using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Domain.Model.Queries;

/// <summary>
///     Query to get a user by its identifier.
/// </summary>
/// <param name="UserId">The identifier of the user to find.</param>
public record GetUserByIdQuery(UserId UserId);
