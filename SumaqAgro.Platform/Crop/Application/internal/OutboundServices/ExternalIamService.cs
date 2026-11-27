using SumaqAgro.Platform.Iam.Interfaces.Acl;
namespace SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
public class ExternalIamService(IIamContextFacade iam) : IExternalIamService
{
    public Task<string> FetchEmail(long id,CancellationToken ct) => iam.FetchEmailByUserId(id,ct);
}
