using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Queries;

namespace SumaqAgro.Platform.Iam.Application.QueryServices;

/// <summary>
///     Represents the user query service in the SumaqAgro platform.
/// </summary>
public interface IUserQueryService
{
    /// <summary>
    ///     Handles the get user by id query.
    /// </summary>
    /// <param name="query">The <see cref="GetUserByIdQuery" /> query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="User" /> if found, otherwise null.</returns>
    Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get user by email query.
    /// </summary>
    /// <param name="query">The <see cref="GetUserByEmailQuery" /> query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="User" /> if found, otherwise null.</returns>
    Task<User?> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get all users query.
    /// </summary>
    /// <param name="query">The <see cref="GetAllUsersQuery" /> query to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The collection of every <see cref="User" />.</returns>
    Task<IEnumerable<User>> Handle(GetAllUsersQuery query, CancellationToken cancellationToken);
}
