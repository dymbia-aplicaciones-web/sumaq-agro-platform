using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SumaqAgro.Platform.Iam.Application.Internal.CommandServices;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Application.Internal.QueryServices;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Domain.Repositories;
using SumaqAgro.Platform.Iam.Infrastructure.Hashing.BCrypt.Services;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Jwt.Services;
using SumaqAgro.Platform.Iam.Infrastructure.Tokens.Recovery;
using SumaqAgro.Platform.Shared.Domain.Repositories;

namespace SharedIam.Verification;

internal sealed class Fixture
{
    public const long AccountId = (long)int.MaxValue + 1234;
    public const string Email = "ana@example.com";
    public const string Password = "valid-password";
    public static readonly string Key = Convert.ToBase64String(Enumerable.Range(1, 64).Select(i => (byte)i).ToArray());
    public User User { get; } = Account();
    public PasswordResetToken? Token { get; private set; }
    public string? RawToken { get; private set; }
    public int Saves { get; private set; }
    public bool EmailEnabled { get; set; } = true;
    public bool ProviderFails { get; set; }
    public bool RepositoryFails { get; set; }
    public bool ConcurrentReset { get; set; }
    public bool DuplicateEmail { get; set; }
    public bool RegistrationCommitted { get; private set; }
    public bool InvitationsAccepted { get; private set; }
    public User? AddedUser { get; private set; }
    public IHashingService Hashing { get; } = new HashingService();
    public SecurePasswordResetTokenCodec Codec { get; } = new();
    public IUserRepository Users { get; }
    public IRoleRepository Roles { get; }
    public IUnitOfWork UnitOfWork { get; }
    public IPasswordResetTokenRepository Tokens { get; }
    public IPasswordResetEmail Sender { get; }
    public IInitialProfiles Profiles { get; }
    public TokenService Jwt { get; } = new(Options.Create(new TokenSettings { Secret = Key, ExpirationMinutes = 30 }),
        NullLogger<TokenService>.Instance);

    public Fixture()
    {
        Users = Stub.For<IUserRepository>((method, args) => method.Name switch
        {
            "FindByEmailAsync" => RepositoryFails ? throw new InvalidOperationException("simulated database outage") :
                Task.FromResult(((EmailAddress)args![0]!).Value == Email ? User : null),
            "FindByIdAsync" or "FindByIdAsNoTrackingAsync" => Task.FromResult((long)args![0]! == AccountId ? User : null),
            "ExistsByEmailAsync" => Task.FromResult(DuplicateEmail),
            "BeginRegistrationAsync" => Task.FromResult(Stub.For<IUserRegistrationTransaction>((m, _) => m.Name switch
            {
                "CommitAsync" => Commit(),
                "DisposeAsync" => ValueTask.CompletedTask,
                _ => throw new NotSupportedException(m.Name)
            })),
            "AddAsync" => AddUser((User)args![0]!),
            "Detach" => null,
            "ListAsNoTrackingAsync" => Task.FromResult<IEnumerable<User>>([User]),
            _ => throw new NotSupportedException(method.Name)
        });
        Roles = Stub.For<IRoleRepository>((method, args) => method.Name switch
        {
            "FindByNameAsync" => Task.FromResult<Role?>(new Role((ERoles)args![0]!)),
            _ => throw new NotSupportedException(method.Name)
        });
        UnitOfWork = Stub.For<IUnitOfWork>((_, _) => Save());
        Tokens = Stub.For<IPasswordResetTokenRepository>((method, args) => method.Name switch
        {
            "Add" => AddToken((PasswordResetToken)args![0]!),
            "FindByDigestAsync" => Task.FromResult(Token?.Digest == (string)args![0]! ? Token : null),
            _ => throw new NotSupportedException(method.Name)
        });
        Sender = Stub.For<IPasswordResetEmail>((method, args) => method.Name switch
        {
            "get_IsEnabled" => EmailEnabled,
            "SendAsync" => Send((string)args![1]!),
            _ => throw new NotSupportedException(method.Name)
        });
        Profiles = Stub.For<IInitialProfiles>((method, _) => method.Name switch
        {
            "AcceptAgronomistInvitationsAsync" => Accept(),
            "Create" => null,
            _ => throw new NotSupportedException(method.Name)
        });
    }

    public PasswordRecoveryService Recovery => new(Users, Tokens, Sender, Codec, Hashing, UnitOfWork, TimeProvider.System);
    public UserCommandService Commands => new(Users, Roles, UnitOfWork, Hashing, Jwt, Profiles);
    public UserQueryService Queries => new(Users);
    public void SetToken(DateTime expiry)
    {
        RawToken = Codec.Generate();
        Token = new PasswordResetToken(Codec.Hash(RawToken), AccountId, expiry);
    }

    private object? AddToken(PasswordResetToken token) { Token = token; return null; }
    private Task Send(string token) { RawToken = token; return ProviderFails ? Task.FromException(new HttpRequestException("simulated provider outage")) : Task.CompletedTask; }
    private Task Save() { Saves++; return ConcurrentReset ? Task.FromException(new DbUpdateConcurrencyException("simulated race")) : Task.CompletedTask; }
    private Task Commit() { RegistrationCommitted = true; return Task.CompletedTask; }
    private Task Accept() { InvitationsAccepted = true; return Task.CompletedTask; }
    private Task AddUser(User user)
    {
        AddedUser = user;
        SetId(user);
        return Task.CompletedTask;
    }
    public static User Account()
    {
        var user = new User(new EmailAddress(Email), new HashingService().HashPassword(Password));
        user.GrantRole(new Role(ERoles.Farmer));
        SetId(user);
        return user;
    }
    private static void SetId(User user) => typeof(User).GetField("<Id>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance)!
        .SetValue(user, new UserId(AccountId));
}
