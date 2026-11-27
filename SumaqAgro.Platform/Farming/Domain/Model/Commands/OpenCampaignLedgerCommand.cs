using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Commands;
public record OpenCampaignLedgerCommand(long CropCampaignId, string YieldUnit);
