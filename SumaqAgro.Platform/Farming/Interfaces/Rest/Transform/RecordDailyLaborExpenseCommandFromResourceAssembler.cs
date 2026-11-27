using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class RecordDailyLaborExpenseCommandFromResourceAssembler
{
    public static RecordDailyLaborExpenseCommand ToCommandFromResource(long id, RecordDailyLaborExpenseResource r) => new(id, r.Activity, r.Workers, r.Days, r.DailyWage, r.ExpenseDate!.Value, r.ClientSyncId);
}
