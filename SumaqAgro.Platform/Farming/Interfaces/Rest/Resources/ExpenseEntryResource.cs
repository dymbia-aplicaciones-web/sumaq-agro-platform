using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record ExpenseEntryResource(
    long Id,
    string Category,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Total,
    DateOnly ExpenseDate,
    string? Notes,
    string? ClientSyncId);
