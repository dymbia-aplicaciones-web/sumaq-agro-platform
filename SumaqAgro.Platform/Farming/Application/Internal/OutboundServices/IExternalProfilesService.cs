namespace SumaqAgro.Platform.Farming.Application.Internal.OutboundServices;
public interface IExternalProfilesService { Task<bool> ManagesMember(long directorId, long cooperativeId, long memberId, CancellationToken ct); }
