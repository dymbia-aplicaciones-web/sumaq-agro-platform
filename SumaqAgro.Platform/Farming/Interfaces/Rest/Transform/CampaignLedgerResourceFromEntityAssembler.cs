using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class CampaignLedgerResourceFromEntityAssembler
{
    public static CampaignLedgerResource ToResourceFromEntity(CampaignLedger e) => new(e.Id, e.CropCampaignId, e.YieldUnit, e.ExpectedYield, e.ActualYield, e.Frozen, e.Currency, e.TotalInvestment, e.BreakevenPrice, e.Entries.Select(ExpenseEntryResourceFromEntityAssembler.ToResourceFromEntity));
}
