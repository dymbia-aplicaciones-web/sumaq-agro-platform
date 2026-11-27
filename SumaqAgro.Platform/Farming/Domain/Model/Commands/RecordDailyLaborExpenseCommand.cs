using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Commands;
public record RecordDailyLaborExpenseCommand(long CampaignLedgerId, string Activity, int Workers, int Days, decimal DailyWage, DateOnly ExpenseDate, string? ClientSyncId);
