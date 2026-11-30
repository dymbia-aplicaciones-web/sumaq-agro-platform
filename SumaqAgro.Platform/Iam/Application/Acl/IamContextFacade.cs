using SumaqAgro.Platform.Iam.Application.QueryServices;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Queries;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Interfaces.Acl;

namespace SumaqAgro.Platform.Iam.Application.Acl;

/// <summary>
///     Facade of the IAM context.
/// </summary>
/// <param name="userQueryService">The user query service.</param>
public class IamContextFacade(IUserQueryService userQueryService) : IIamContextFacade
{
    public async Task<long> FetchUserIdByEmail(string email, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(email) ? 0 :
            (await FetchAccountByEmail(email, cancellationToken))?.Id ?? 0;

    public async Task<string> FetchEmailByUserId(long userId, CancellationToken cancellationToken) =>
        userId <= 0 ? string.Empty :
            (await FetchAccountByUserId(userId, cancellationToken))?.Email ?? string.Empty;

    public async Task<bool> UserHasRole(long userId, string roleName, CancellationToken cancellationToken) =>
        userId > 0 && roleName is not null &&
            (await FetchAccountByUserId(userId, cancellationToken))?.HasRole(roleName) == true;

    /// <inheritdoc />
    public async Task<IamAccount?> FetchAccountByEmail(string email, CancellationToken cancellationToken)
    {
        var user = await userQueryService.Handle(new GetUserByEmailQuery(new EmailAddress(email)), cancellationToken);
        return ToAccount(user);
    }

    /// <inheritdoc />
    public async Task<IamAccount?> FetchAccountByUserId(long userId, CancellationToken cancellationToken)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(new UserId(userId)), cancellationToken);
        return ToAccount(user);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsUser(long userId, CancellationToken cancellationToken)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(new UserId(userId)), cancellationToken);
        return user is not null;
    }

    private static IamAccount? ToAccount(User? user) =>
        user is null ? null : new IamAccount(user.Id.Value, user.Email, user.RoleNames.ToList());
}
