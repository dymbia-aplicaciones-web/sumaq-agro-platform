using SumaqAgro.Platform.Iam.Application.QueryServices;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Queries;
using SumaqAgro.Platform.Iam.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Application.Internal.QueryServices;

/// <summary>
///     User query service.
/// </summary>
/// <param name="userRepository">The user repository.</param>
public class UserQueryService(IUserRepository userRepository) : IUserQueryService
{
    /// <inheritdoc />
    public async Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        return await userRepository.FindByIdAsNoTrackingAsync(query.UserId.Value, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User?> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken)
    {
        return await userRepository.FindByEmailAsync(query.Email, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<User>> Handle(GetAllUsersQuery query, CancellationToken cancellationToken)
    {
        return await userRepository.ListAsNoTrackingAsync(cancellationToken);
    }
}
