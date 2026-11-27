using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Domain.Model;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Domain.Model.Errors;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SumaqAgro.Platform.Iam.Application.Internal.CommandServices;

/// <summary>
///     User command service.
/// </summary>
/// <param name="userRepository">The user repository.</param>
/// <param name="roleRepository">The role repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="hashingService">The hashing service.</param>
/// <param name="tokenService">The token service.</param>
public class UserCommandService(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork,
    IHashingService hashingService,
    ITokenService tokenService)
    : IUserCommandService
{
    /// <inheritdoc />
    public async Task<Result<User>> Handle(SignUpCommand command, CancellationToken cancellationToken)
    {
        var role = await roleRepository.FindByNameAsync(command.Role, cancellationToken);
        if (role is null)
            return Result<User>.Failure(IamErrors.RoleNotFound, IamError.RoleNotFound);

        var email = new EmailAddress(command.Email);
        var user = new User(email, hashingService.Hash(command.Password));
        user.GrantRole(role);

        await using var transaction = await userRepository.BeginRegistrationAsync(cancellationToken);
        await userRepository.AddAsync(user, cancellationToken);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 })
        {
            userRepository.Detach(user);
            return Result<User>.Failure(IamErrors.EmailAlreadyRegisteredWithEmail(email.Value),
                IamError.EmailAlreadyRegistered);
        }

        // The identifier is only known after the insert, so the event is recorded afterwards
        user.RecordRegistration(command.FirstName, command.LastName);
        await unitOfWork.CompleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<User>.Success(user);
    }

    /// <inheritdoc />
    public async Task<Result<(User user, string token)>> Handle(SignInCommand command,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByEmailAsync(new EmailAddress(command.Email), cancellationToken);
        var passwordMatches = hashingService.Verify(command.Password, user?.PasswordHash);

        if (user is null || !passwordMatches)
            return Result<(User, string)>.Failure(IamErrors.InvalidCredentials, IamError.InvalidCredentials);

        return Result<(User, string)>.Success((user, tokenService.GenerateToken(user)));
    }
}
