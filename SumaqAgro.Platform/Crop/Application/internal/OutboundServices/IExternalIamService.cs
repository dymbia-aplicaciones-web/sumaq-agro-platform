namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public interface IExternalIamService { Task<string> FetchEmail(long userId,CancellationToken ct); }
