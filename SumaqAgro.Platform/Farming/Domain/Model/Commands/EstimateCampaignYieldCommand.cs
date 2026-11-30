using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Commands;
public record EstimateCampaignYieldCommand(long CampaignLedgerId, decimal ExpectedYield, decimal? ActualYield);
