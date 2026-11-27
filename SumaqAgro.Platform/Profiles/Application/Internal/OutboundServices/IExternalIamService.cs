namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
public interface IExternalIamService
{
    Task<long?> FindFarmerUserIdByEmail(string email, CancellationToken ct);
    Task<long?> FindAgronomistUserIdByEmail(string email, CancellationToken ct);
    Task<bool> IsFarmer(long id, CancellationToken ct);
    Task<bool> IsAgronomist(long id, CancellationToken ct);
    Task<string?> FetchEmailByUserId(long id, CancellationToken ct);
}
