using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using SumaqAgro.Platform.Subscriptions.Application.CommandServices;
using SumaqAgro.Platform.Subscriptions.Application.Internal.CommandServices;
using SumaqAgro.Platform.Subscriptions.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Subscriptions.Application.QueryServices;
using SumaqAgro.Platform.Subscriptions.Domain.Model;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SharedIam.Verification;

internal static class SubscriptionsChecks
{
    private static readonly SubscriptionFixture HttpFixture = new();
    public static void Register(IServiceCollection services)
    {
        services.AddSingleton<ISubscriptionCommandService>(HttpFixture.Service);
        services.AddSingleton(Stub.For<IPlanQueryService>((_, _) => Task.FromResult<IEnumerable<Plan>>(HttpFixture.Plans.Values.ToArray())));
        services.AddSingleton(Stub.For<ISubscriptionQueryService>((_, _) => Task.FromResult(HttpFixture.Subscription)));
        services.AddSingleton(Stub.For<IPaymentQueryService>((_, _) => Task.FromResult<IEnumerable<Payment>>(HttpFixture.Payments.Values.ToArray())));
    }
    public static async Task Run(HttpClient http, string token, Action<bool, string> check)
    {
        bool Rejects(Action action) { try { action(); return false; } catch (ArgumentException) { return true; } }
        var day = new DateOnly(2026, 1, 1);
        check(Rejects(() => _ = new Plan(EPlanCode.Seed, 0m, 490m, 4, 0, 0)) &&
            Rejects(() => _ = new Plan(EPlanCode.Seed, 49m, 490m, -1, 0, 0)), "plans require positive prices and nonnegative quotas");
        check(Rejects(() => _ = new SubscriptionPeriod(day, day.AddDays(-1))), "subscription period rejects reversed dates");
        check(new SubscriptionPeriod(day, day.AddMonths(1)).Covers(day.AddMonths(1)), "subscription access includes the last paid day");
        var sub = new Subscription(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly, day, day.AddMonths(1));
        sub.CancelRenewal();
        check(sub.Status == ESubscriptionStatus.Cancelled && sub.Period.Covers(day), "cancellation preserves paid access");
        sub.Renew(EBillingCycle.Annual, day.AddDays(5));
        check(sub.EndDate == new DateOnly(2027, 2, 1) && sub.StartDate == day && sub.Status == ESubscriptionStatus.Active,
            "renewal preserves remaining days and reactivates a cancelled subscription");
        sub.Renew(EBillingCycle.Monthly, new DateOnly(2028, 1, 31));
        check(sub.StartDate == new DateOnly(2028, 1, 31) && sub.EndDate == new DateOnly(2028, 2, 29), "expired renewal starts on approval date with calendar month boundaries");
        check(Rejects(() => _ = new ConfirmPaymentCommand("../other", null)) && Rejects(() => _ = new ConfirmPaymentCommand(new string('1', 31), null)) &&
            new ConfirmPaymentCommand(" 123 ", null).ProviderPaymentId == "123", "payment command validates and trims provider IDs");

        var f = new SubscriptionFixture();
        f.Plans.Clear();
        var seeder = new PlanCommandService(f.PlanRepository, f.UnitOfWork);
        await seeder.Handle(new SeedPlansCommand(), default);
        check(f.Plans[EPlanCode.Seed].MonthlyPrice == 49m && f.Plans[EPlanCode.Seed].RegisteredPlotLimit == 4 &&
            f.Plans[EPlanCode.CooperativePro].MonthlyPrice == 189m && f.Plans[EPlanCode.CooperativePro].ProducerLimit == 50 &&
            f.Plans[EPlanCode.CooperativePro].RegisteredPlotLimit == 50, "catalog seeding matches Spring prices and quotas");
        f.Plans[EPlanCode.Seed] = new Plan(EPlanCode.Seed, 77m, 770m, 8, 0, 0);
        await seeder.Handle(new SeedPlansCommand(), default);
        check(f.Plans[EPlanCode.Seed].MonthlyPrice == 77m && f.Writes == 1, "catalog seeding preserves customized existing plans");

        f = new SubscriptionFixture { Subscription = new Subscription(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly, day, day.AddMonths(1)) };
        f.Subscription.CancelRenewal();
        var facade = new SumaqAgro.Platform.Subscriptions.Application.Acl.SubscriptionsContextFacade(
            Stub.For<ISubscriptionQueryService>((_, _) => Task.FromResult(f.Subscription)),
            Stub.For<IPlanQueryService>((_, _) => Task.FromResult<IEnumerable<Plan>>(f.Plans.Values)), f.Subscriptions, f.Clock);
        check(await facade.FetchCurrentSeedPlotLimit(Fixture.AccountId, default) == 4,
            "subscription facade preserves seed quota for a cancelled but paid period");
        check(await facade.FetchCurrentMemberLimit(Fixture.AccountId, default) is null,
            "subscription facade does not grant cooperative quota to a seed subscription");

        f = new SubscriptionFixture();
        var checkout = await f.Service.Handle(new StartPaymentCheckoutCommand(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly), default);
        check(checkout.IsSuccess && checkout.Value!.Reference.StartsWith("mp-") && f.CheckoutRequest!.Amount == 49m &&
            f.Payments.Values.Single().IsPending && f.Locks == 0, "checkout persists a pending payment only after provider success without an account transaction");
        f = new SubscriptionFixture { ProviderFails = true };
        checkout = await f.Service.Handle(new StartPaymentCheckoutCommand(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly), default);
        check(Equals(checkout.Error, SubscriptionsError.PaymentGatewayError) && f.Payments.Count == 0 && f.Writes == 0, "provider outage leaves no orphan pending payment");
        f = new SubscriptionFixture { Subscription = new Subscription(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly, day, day.AddMonths(1)) };
        checkout = await f.Service.Handle(new StartPaymentCheckoutCommand(Fixture.AccountId, EPlanCode.CooperativePro, EBillingCycle.Monthly), default);
        check(Equals(checkout.Error, SubscriptionsError.PlanMismatch) && f.CheckoutRequest is null, "plan mismatch rejects checkout before contacting provider");
        f = new SubscriptionFixture();
        var demo = await f.Service.Handle(new PaymentCommand(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly, EPaymentStatus.Pending), default);
        check(Equals(demo.Error, SubscriptionsError.InvalidPayment) && f.Writes == 0, "demo accepts only completed or rejected outcomes");
        demo = await f.Service.Handle(new PaymentCommand(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly, EPaymentStatus.Rejected), default);
        check(demo.IsSuccess && demo.Value!.Status == EPaymentStatus.Rejected && f.Subscription is null, "rejected first demo payment does not activate a subscription");
        demo = await f.Service.Handle(new PaymentCommand(Fixture.AccountId, EPlanCode.Seed, EBillingCycle.Monthly, EPaymentStatus.Completed), default);
        check(demo.IsSuccess && f.Subscription!.StartDate == day, "demo approval uses Lima date instead of UTC date");

        f = new SubscriptionFixture();
        var payment = f.Pending();
        var confirmation = await f.Service.Handle(new ConfirmPaymentCommand("123", 42), default);
        check(Equals(confirmation.Error, SubscriptionsError.PaymentNotFound) && f.Locks == 0, "confirmation hides another account's payment with not found");
        f.Provider = f.Provider! with { Amount = 48m };
        confirmation = await f.Service.Handle(new ConfirmPaymentCommand("123", Fixture.AccountId), default);
        check(Equals(confirmation.Error, SubscriptionsError.ChargedAmountMismatch) && f.Writes == 0 && payment.IsPending, "approval requires exact charged amount");
        f.Provider = f.Provider with { Amount = 49m, Currency = "pen" };
        confirmation = await f.Service.Handle(new ConfirmPaymentCommand("123", Fixture.AccountId), default);
        check(Equals(confirmation.Error, SubscriptionsError.ChargedAmountMismatch) && f.Subscription is null, "approval requires exact PEN currency as in Spring");
        f.Provider = f.Provider with { Currency = "PEN", Status = EProviderPaymentStatus.Pending };
        confirmation = await f.Service.Handle(new ConfirmPaymentCommand("123", Fixture.AccountId), default);
        check(confirmation.IsSuccess && payment.IsPending && f.Writes == 0, "pending provider outcome does not activate subscription");
        f.Provider = f.Provider with { Status = EProviderPaymentStatus.Rejected };
        confirmation = await f.Service.Handle(new ConfirmPaymentCommand("123", Fixture.AccountId), default);
        check(confirmation.IsSuccess && payment.Status == EPaymentStatus.Rejected && payment.ProviderPaymentId == "123", "provider rejection is recorded as REJECTED");
        f.Provider = f.Provider with { Status = EProviderPaymentStatus.Approved };
        confirmation = await f.Service.Handle(new ConfirmPaymentCommand("123", Fixture.AccountId), default);
        check(confirmation.Value!.Status == EPaymentStatus.Rejected && f.Writes == 1 && f.Subscription is null, "terminal payment outcome cannot be changed by a later notification");
        f = new SubscriptionFixture();
        var referencePayment = f.Pending();
        var referenceCommand = new ConfirmCheckoutCommand(referencePayment.Reference, Fixture.AccountId);
        var hiddenCheckout = await f.Service.Handle(referenceCommand with { UserId = 42 }, default);
        check(Equals(hiddenCheckout.Error, SubscriptionsError.PaymentNotFound) && f.ProviderReads == 0,
            "reference polling never asks the provider about another account's checkout");
        var approvedPayment = f.Provider!;
        f.Provider = null;
        var pendingCheckout = await f.Service.Handle(referenceCommand, default);
        check(pendingCheckout.Value!.IsPending && f.Writes == 0, "checkout remains pending before an approval");
        f.Provider = approvedPayment;
        var completedCheckout = await f.Service.Handle(referenceCommand, default);
        await f.Service.Handle(referenceCommand, default);
        check(completedCheckout.Value!.Status == EPaymentStatus.Completed && f.Writes == 1,
            "reference polling activates an approved checkout only once");

        f = new SubscriptionFixture { SynchronizeLookups = true };
        f.Pending();
        var confirmations = await Task.WhenAll(
            f.Service.Handle(new ConfirmPaymentCommand("123", Fixture.AccountId), default),
            f.Service.Handle(new ConfirmPaymentCommand("123", null), default));
        check(confirmations.All(r => r.IsSuccess) && f.Writes == 1 && f.Subscription!.EndDate == day.AddMonths(1) && f.Rereads == 2,
            "browser and webhook confirmations with stale snapshots activate once after lock and re-read");

        http.DefaultRequestHeaders.Authorization = null;
        var response = await http.GetAsync("/api/v1/plans");
        check(response.StatusCode == HttpStatusCode.Unauthorized, "plan catalog requires authentication");
        response = await http.PostAsJsonAsync("/api/v1/payment-notifications", new { type = "payment", data = new { id = "bad" } });
        check(response.StatusCode == HttpStatusCode.OK && HttpFixture.ProviderReads == 0, "anonymous webhook ignores invalid IDs without contacting provider");
        http.DefaultRequestHeaders.Authorization = new("Bearer", token);
        response = await http.GetAsync("/api/v1/subscriptions/me");
        check(response.StatusCode == HttpStatusCode.NoContent, "HTTP subscription returns 204 when account has none");
        response = await http.PostAsJsonAsync("/api/v1/subscriptions/me/demo-payments", new { planCode = "SEED", billingCycle = "MONTHLY" });
        check(response.StatusCode == HttpStatusCode.NotFound, "demo payments are disabled by default");
        response = await http.PostAsJsonAsync("/api/v1/subscriptions/me/checkout", new { planCode = "SEED", billingCycle = "MONTHLY" });
        check(response.StatusCode == HttpStatusCode.NotFound, "old checkout verb route is removed");
        response = await http.PostAsJsonAsync("/api/v1/subscriptions/me/checkout-sessions", new { planCode = "COOPERATIVE_PRO", billingCycle = "MONTHLY" });
        check(response.StatusCode == HttpStatusCode.Forbidden && HttpFixture.CheckoutRequest is null, "farmer cannot purchase a director plan");
        response = await http.PostAsJsonAsync("/api/v1/subscriptions/me/payment-confirmations", new { providerPaymentId = "123" });
        check(response.StatusCode == HttpStatusCode.BadRequest, "confirmation requires Spring paymentId JSON field");
        response = await http.PostAsJsonAsync("/api/v1/subscriptions/me/checkout-sessions", new { planCode = "SEED", billingCycle = "MONTHLY" });
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.StatusCode == HttpStatusCode.Created && json.GetProperty("amount").GetDecimal() == 49m && json.GetProperty("checkoutUrl").GetString()!.StartsWith("https://"), "HTTP checkout returns Spring price and checkout links");
        var reference = json.GetProperty("reference").GetString()!;
        HttpFixture.Provider = new ProviderPayment("123", reference, EProviderPaymentStatus.Approved, 49m, "PEN");
        http.DefaultRequestHeaders.Authorization = null;
        response = await http.PostAsJsonAsync("/api/v1/payment-notifications", new { type = "payment", data = new { id = 123 } });
        check(response.StatusCode == HttpStatusCode.OK && HttpFixture.Subscription is not null, "anonymous JSON webhook reads the provider and activates the subscription");
        response = await http.PostAsync("/api/v1/payment-notifications?type=payment&data.id=123", null);
        check(response.StatusCode == HttpStatusCode.OK, "anonymous query webhook accepts data.id without a JSON body");
        response = await http.PostAsync("/api/v1/payment-notifications?topic=payment&id=123", null);
        check(response.StatusCode == HttpStatusCode.OK, "anonymous IPN notification accepts topic and id");
        var writes = HttpFixture.Writes;
        http.DefaultRequestHeaders.Authorization = new("Bearer", token);
        response = await http.PostAsJsonAsync("/api/v1/subscriptions/me/payment-confirmations", new { paymentId = "123" });
        json = await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.StatusCode == HttpStatusCode.OK && json.GetProperty("status").GetString() == "COMPLETED" && HttpFixture.Writes == writes,
            "HTTP browser confirmation after webhook is idempotent");
        response = await http.PostAsync("/api/v1/subscriptions/me/cancellation", null);
        check(response.StatusCode == HttpStatusCode.OK && HttpFixture.Subscription!.Status == ESubscriptionStatus.Cancelled,
            "HTTP cancellation preserves the subscription and changes status");
        var api = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        check(!api.GetProperty("paths").TryGetProperty("/api/v1/subscriptions/me/demo-payments", out _),
            "disabled demo controller is absent from OpenAPI");
        check(!api.GetProperty("paths").GetProperty("/api/v1/payment-notifications").GetProperty("post").TryGetProperty("security", out _),
            "OpenAPI exposes provider webhook as anonymous");
        await MercadoPagoChecks.Run(check);
    }
}
