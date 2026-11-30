using SumaqAgro.Platform.Iam.Interfaces.Acl;
namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
public class ExternalIamService(IIamContextFacade iam) : IExternalIamService
{
    private async Task<long?> Find(string email, string role, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        var id = await iam.FetchUserIdByEmail(email.Trim().ToLowerInvariant(), ct);
        return id > 0 && await iam.UserHasRole(id, role, ct) ? id : null;
    }
    public Task<long?> FindFarmerUserIdByEmail(string email, CancellationToken ct) => Find(email, "ROLE_FARMER", ct);
    public Task<long?> FindAgronomistUserIdByEmail(string email, CancellationToken ct) => Find(email, "ROLE_AGRONOMIST", ct);
    public Task<bool> IsFarmer(long id, CancellationToken ct) => iam.UserHasRole(id, "ROLE_FARMER", ct);
    public Task<bool> IsAgronomist(long id, CancellationToken ct) => iam.UserHasRole(id, "ROLE_AGRONOMIST", ct);
    public async Task<string?> FetchEmailByUserId(long id, CancellationToken ct) => id <= 0 ? null : await iam.FetchEmailByUserId(id, ct);
}
