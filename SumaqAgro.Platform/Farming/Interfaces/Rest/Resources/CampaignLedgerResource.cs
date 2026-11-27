using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record CampaignLedgerResource(
    long Id,
    long CropCampaignId,
    string YieldUnit,
    decimal ExpectedYield,
    decimal? ActualYield,
    bool Frozen,
    string Currency,
    decimal TotalInvestment,
    decimal BreakevenPrice,
    IEnumerable<ExpenseEntryResource> Entries);
