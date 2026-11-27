using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Commands;
public record RecordFieldFreightExpenseCommand(long CampaignLedgerId, string Route, decimal Cost, DateOnly ExpenseDate, string? ClientSyncId);
