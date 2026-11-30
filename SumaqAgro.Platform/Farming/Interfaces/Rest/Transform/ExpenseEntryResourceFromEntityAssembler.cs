using SumaqAgro.Platform.Farming.Domain.Model.Entities;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class ExpenseEntryResourceFromEntityAssembler
{
    public static ExpenseEntryResource ToResourceFromEntity(ExpenseEntry e) => new(e.Id, e.Category, e.Description, e.Quantity, e.UnitPrice, e.Total, e.ExpenseDate, e.Notes, e.ClientSyncId);
}
