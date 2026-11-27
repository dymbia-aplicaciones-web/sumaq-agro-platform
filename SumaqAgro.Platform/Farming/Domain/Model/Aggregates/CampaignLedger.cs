using SumaqAgro.Platform.Farming.Domain.Model.Entities;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
namespace SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
public class CampaignLedger : AggregateRoot
{
    private CampaignLedger() { }
    public CampaignLedger(long cropCampaignId, string yieldUnit)
    {
        if (cropCampaignId <= 0 || yieldUnit is not ("SACK" or "QUINTAL")) throw new ArgumentException("Invalid campaign or yield unit.");
        CropCampaignId = cropCampaignId; YieldUnit = yieldUnit;
    }
    private readonly List<ExpenseEntry> _entries = [];
    public long Id { get; private set; }
    public CropCampaignId CropCampaignId { get; private set; }
    public string YieldUnit { get; private set; } = "";
    public decimal ExpectedYield { get; private set; }
    public decimal? ActualYield { get; private set; }
    public bool Frozen { get; private set; }
    public string Currency { get; private set; } = "PEN";
    public Guid Version { get; private set; } = Guid.NewGuid();
    public IReadOnlyCollection<ExpenseEntry> Entries => _entries.AsReadOnly();
    public decimal TotalInvestment => _entries.Sum(e => e.Total);
    public decimal BreakevenPrice => (ActualYield is > 0 ? ActualYield.Value : ExpectedYield) is > 0 and var yield
        ? new Money(TotalInvestment, Currency).Divide(yield).Amount : 0m;
    private void EnsureMutable() { if (Frozen) throw new InvalidOperationException("The ledger is frozen."); }
    public void Freeze() { Frozen = true; Version = Guid.NewGuid(); }
    public void Estimate(decimal expected, decimal? actual)
    {
        EnsureMutable(); if (expected <= 0 || actual is < 0) throw new ArgumentException("Invalid campaign yield.");
        ExpectedYield = expected; ActualYield = actual; Version = Guid.NewGuid();
    }
    public ExpenseEntry Record(string category, string description, decimal quantity, decimal price, DateOnly day, string? syncId)
    {
        EnsureMutable();
        if (!string.IsNullOrWhiteSpace(syncId) && _entries.FirstOrDefault(e => e.ClientSyncId == syncId.Trim()) is { } existing) return existing;
        var entry = new ExpenseEntry(category, description, quantity, price, day, syncId);
        _entries.Add(entry); Version = Guid.NewGuid(); return entry;
    }
}
