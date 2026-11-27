using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Entities;
public class ExpenseEntry
{
    private ExpenseEntry() { }
    public ExpenseEntry(string category, string description, decimal quantity, decimal unitPrice, DateOnly expenseDate, string? clientSyncId)
    {
        if (category is not ("INPUTS" or "LABOR" or "FREIGHT") || string.IsNullOrWhiteSpace(description) || description.Trim().Length > 120 || quantity <= 0 || unitPrice <= 0 || expenseDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Invalid expense data.");
        var price = new Money(unitPrice);
        if (price.Amount <= 0) throw new ArgumentException("Unit price must be positive after rounding.");
        Category = category; Description = description.Trim(); Quantity = quantity; UnitPrice = price.Amount;
        ExpenseDate = expenseDate; ClientSyncId = string.IsNullOrWhiteSpace(clientSyncId) ? null : clientSyncId.Trim();
    }
    public long Id { get; private set; }
    public string Category { get; private set; } = "";
    public string Description { get; private set; } = "";
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Total => new Money(UnitPrice).Multiply(Quantity).Amount;
    public DateOnly ExpenseDate { get; private set; }
    public string? Notes { get; private set; }
    public string? ClientSyncId { get; private set; }
}
