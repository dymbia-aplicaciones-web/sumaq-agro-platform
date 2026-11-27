using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Iam.Domain.Model.Queries;

/// <summary>
///     Query to get a user by its email address.
/// </summary>
/// <param name="Email">The email address of the user to find.</param>
public record GetUserByEmailQuery(EmailAddress Email);
