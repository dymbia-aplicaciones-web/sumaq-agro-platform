using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Subscriptions.Application.Internal.CommandServices;
using SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Domain.Repositories;

namespace SharedIam.Verification;

internal sealed class SubscriptionFixture
{
    public readonly Dictionary<EPlanCode, Plan> Plans = new()
    {
        [EPlanCode.Seed] = new(EPlanCode.Seed, 49m, 490m, 4, 0, 0),
        [EPlanCode.CooperativePro] = new(EPlanCode.CooperativePro, 189m, 1890m, 50, 50, 0),
        [EPlanCode.TechnicalAdvisor] = new(EPlanCode.TechnicalAdvisor, 89m, 890m, 0, 0, 20)
    };
    public readonly Dictionary<string, Payment> Payments = [];
    public Subscription? Subscription;
    public ProviderPayment? Provider;
    public CheckoutRequest? CheckoutRequest;
    public bool ProviderFails;
    public bool SynchronizeLookups;
    public int Writes, Commits, Locks, Rereads, ProviderReads;
    private int _lookups;
    private readonly TaskCompletionSource _bothLookedUp = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly SemaphoreSlim _account = new(1, 1);
    public IPlanRepository PlanRepository { get; }
    public ISubscriptionRepository Subscriptions { get; }
    public IPaymentRepository PaymentRepository { get; }
    public IPaymentGateway Gateway { get; }
    public IUnitOfWork UnitOfWork { get; }
    public SubscriptionCommandService Service { get; }
    public TimeProvider Clock { get; } = new FixedClock();

    public SubscriptionFixture()
    {
        PlanRepository = Stub.For<IPlanRepository>((method, args) => method.Name switch
        {
            "FindByCodeAsync" => Task.FromResult(Plans.GetValueOrDefault((EPlanCode)args![0]!)),
            "ExistsByCodeAsync" => Task.FromResult(Plans.ContainsKey((EPlanCode)args![0]!)),
            "AddAsync" => AddPlan((Plan)args![0]!),
            _ => throw new NotSupportedException(method.Name)
        });
        Subscriptions = Stub.For<ISubscriptionRepository>((method, args) => method.Name switch
        {
            "FindByUserIdAsync" or "FindTrackedByUserIdAsync" => Task.FromResult(Subscription),
            "BeginAccountUpdateAsync" => Lock(),
            "AddAsync" => AddSubscription((Subscription)args![0]!),
            _ => throw new NotSupportedException(method.Name)
        });
        PaymentRepository = Stub.For<IPaymentRepository>((method, args) => method.Name switch
        {
            "FindByReferenceAsync" => Lookup((string)args![0]!),
            "FindByReferenceForUpdateAsync" => Reread((string)args![0]!),
            "AddAsync" => AddPayment((Payment)args![0]!),
            _ => throw new NotSupportedException(method.Name)
        });
        Gateway = Stub.For<IPaymentGateway>((method, args) =>
        {
            if (ProviderFails) throw new PaymentGatewayUnavailableException("test outage");
            if (method.Name == "FindPayment") { ProviderReads++; return Task.FromResult(Provider); }
            if (method.Name == "FindApprovedPaymentId")
            {
                ProviderReads++;
                return Task.FromResult(Provider is { Status: EProviderPaymentStatus.Approved } approved &&
                    approved.Reference == (string)args![0]! ? approved.ProviderPaymentId : null);
            }
            CheckoutRequest = (CheckoutRequest)args![0]!;
            return Task.FromResult(new CheckoutSession("preference-1", new Uri("https://payments.example/checkout"), null));
        });
        UnitOfWork = Stub.For<IUnitOfWork>((_, _) => { Writes++; return Task.CompletedTask; });
        Service = new SubscriptionCommandService(Subscriptions, PlanRepository, PaymentRepository, Gateway, UnitOfWork, Clock);
    }

    public Payment Pending(string reference = "mp-test")
    {
        var p = new Payment(reference, Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly, 49m, EPaymentStatus.Pending, Clock.GetUtcNow());
        Payments.Add(reference, p);
        Provider = new ProviderPayment("123", reference, EProviderPaymentStatus.Approved, 49m, "PEN");
        return p;
    }
    private Task AddPlan(Plan plan) { Plans.Add(plan.Code, plan); return Task.CompletedTask; }
    private Task AddSubscription(Subscription subscription) { Subscription = subscription; return Task.CompletedTask; }
    private Task AddPayment(Payment payment) { Payments.Add(payment.Reference, payment); return Task.CompletedTask; }
    private async Task<Payment?> Lookup(string reference)
    {
        var original = Payments.GetValueOrDefault(reference);
        var copy = original is null ? null : new Payment(original.Reference, original.UserId, original.PlanCode,
            original.BillingCycle, original.Amount, original.Status, original.AttemptedAt);
        if (SynchronizeLookups)
        {
            if (Interlocked.Increment(ref _lookups) == 2) _bothLookedUp.SetResult();
            await _bothLookedUp.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }
        return copy;
    }
    private Task<Payment?> Reread(string reference) { Rereads++; return Task.FromResult(Payments.GetValueOrDefault(reference)); }
    private async Task<ISubscriptionTransaction> Lock()
    {
        await _account.WaitAsync();
        Locks++;
        return new Transaction(this);
    }
    private sealed class Transaction(SubscriptionFixture fixture) : ISubscriptionTransaction
    {
        public Task CommitAsync(CancellationToken ct) { fixture.Commits++; return Task.CompletedTask; }
        public ValueTask DisposeAsync() { fixture._account.Release(); return ValueTask.CompletedTask; }
    }
    private sealed class FixedClock : TimeProvider
    {
        // UTC January 2 is still January 1 in Lima.
        public override DateTimeOffset GetUtcNow() => new(2026, 1, 2, 2, 30, 0, TimeSpan.Zero);
    }
}
