using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;

namespace SumaqAgro.Platform.Iam.Application.CommandServices;

/// <summary>
///     Represents the user command service in the SumaqAgro platform.
/// </summary>
public interface IUserCommandService
{
    /// <summary>
    ///     Handles the sign-up command, creating the account and its initial profile.
    /// </summary>
    /// <param name="command">The <see cref="SignUpCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created <see cref="User" />.</returns>
    Task<Result<User>> Handle(SignUpCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the sign-in command, authenticating the credentials and issuing a token.
    /// </summary>
    /// <param name="command">The <see cref="SignInCommand" /> command to handle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authenticated <see cref="User" /> and its access token.</returns>
    Task<Result<(User user, string token)>> Handle(SignInCommand command, CancellationToken cancellationToken);
}
