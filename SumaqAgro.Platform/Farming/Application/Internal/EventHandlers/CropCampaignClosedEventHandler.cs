using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
namespace SumaqAgro.Platform.Farming.Application.Internal.EventHandlers;
public class CropCampaignClosedEventHandler(ICampaignLedgerRepository ledgers, ILogger<CropCampaignClosedEventHandler> logger) : IEventHandler<CropCampaignClosedEvent>
{
    public async Task Handle(CropCampaignClosedEvent e, CancellationToken ct)
    {
        var ledger = await ledgers.FindByCampaign(e.CropCampaignId, ct);
        if (ledger is not null) ledger.Freeze(); else logger.LogWarning("Campaign {CampaignId} has no ledger to freeze.", e.CropCampaignId);
    }
}
