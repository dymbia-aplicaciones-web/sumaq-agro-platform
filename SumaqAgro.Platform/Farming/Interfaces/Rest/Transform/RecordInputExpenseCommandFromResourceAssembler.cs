using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class RecordInputExpenseCommandFromResourceAssembler
{
    public static RecordInputExpenseCommand ToCommandFromResource(long id, RecordInputExpenseResource r) => new(id, r.InputName, r.Quantity, r.UnitPrice, r.ExpenseDate!.Value, r.ClientSyncId);
}
