using SumaqAgro.Platform.Farming.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
namespace SumaqAgro.Platform.Farming.Application.Internal.EventHandlers;
public class CropCampaignStartedEventHandler(ICampaignLedgerRepository ledgers) : IEventHandler<CropCampaignStartedEvent>
{
    // Stage the policy's write; the outer SaveChanges persists it, avoiding a recursive SaveChanges.
    public async Task Handle(CropCampaignStartedEvent e, CancellationToken ct)
    {
        if (await ledgers.FindByCampaign(e.CropCampaignId, ct) is null)
            await ledgers.AddAsync(new CampaignLedger(e.CropCampaignId, e.CropType == "SPECIALTY_COFFEE" ? "QUINTAL" : "SACK"), ct);
    }
}
