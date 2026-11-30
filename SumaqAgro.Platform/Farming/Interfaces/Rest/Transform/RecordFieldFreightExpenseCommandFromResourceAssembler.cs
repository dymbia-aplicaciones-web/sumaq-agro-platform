using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class RecordFieldFreightExpenseCommandFromResourceAssembler
{
    public static RecordFieldFreightExpenseCommand ToCommandFromResource(long id, RecordFieldFreightExpenseResource r) => new(id, r.Route, r.Cost, r.ExpenseDate!.Value, r.ClientSyncId);
}
