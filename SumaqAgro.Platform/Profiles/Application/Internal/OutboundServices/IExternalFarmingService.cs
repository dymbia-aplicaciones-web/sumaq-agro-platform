namespace SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
public interface IExternalFarmingService { Task<long?> FetchProducerUserIdByPlotId(long id, CancellationToken ct); }
