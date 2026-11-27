using System.Text;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;

namespace SumaqAgro.Platform.Iam.Infrastructure.Hashing.BCrypt.Services;

public class HashingService : IHashingService
{
    public string HashPassword(string password) => global::BCrypt.Net.BCrypt.HashPassword(password, workFactor: 10);
    public bool VerifyPassword(string password, string? passwordHash) =>
        !string.IsNullOrWhiteSpace(password) && Encoding.UTF8.GetByteCount(password) <= 72 &&
        !string.IsNullOrEmpty(passwordHash) && global::BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
