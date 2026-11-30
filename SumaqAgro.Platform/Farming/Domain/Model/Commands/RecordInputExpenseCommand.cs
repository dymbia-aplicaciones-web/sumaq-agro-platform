using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Commands;
public record RecordInputExpenseCommand(long CampaignLedgerId, string InputName, decimal Quantity, decimal UnitPrice, DateOnly ExpenseDate, string? ClientSyncId);
