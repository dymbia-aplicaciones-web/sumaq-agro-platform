using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;

namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Model builder extensions for the Subscriptions bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies the Subscriptions configuration to the database model.
    /// </summary>
    /// <param name="builder">The model builder of the database context.</param>
    public static void ApplySubscriptionsConfiguration(this ModelBuilder builder)
    {
        // Plan entity, a seeded catalog keyed by the plan code
        builder.Entity<Plan>().HasKey(plan => plan.Code);
        builder.Entity<Plan>().Property(plan => plan.Code)
            .HasConversion(code => code.ToCode(), value => PlanCodeExtensions.ToPlanCode(value)!.Value)
            .IsRequired()
            .HasMaxLength(32);
        builder.Entity<Plan>().Property(plan => plan.MonthlyPrice).HasPrecision(10, 2).IsRequired();
        builder.Entity<Plan>().Property(plan => plan.AnnualPrice).HasPrecision(10, 2).IsRequired();
        // The catalog is also seeded at startup by PlanCatalogReadyEventHandler; keeping the rows here
        // means an existing database is not rewritten by this configuration
        builder.Entity<Plan>().HasData(
            new Plan(EPlanCode.Seed, 19m, 190m, 3, 0, 0),
            new Plan(EPlanCode.CooperativePro, 149m, 1490m, 0, 100, 0),
            new Plan(EPlanCode.TechnicalAdvisor, 89m, 890m, 0, 0, 20));

        // Subscription aggregate
        builder.Entity<Subscription>().HasKey(subscription => subscription.Id);
        builder.Entity<Subscription>().Property(subscription => subscription.Id)
            .HasConversion(new StronglyTypedIdConverter<SubscriptionId, long>(id => id.Value,
                value => new SubscriptionId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Subscription>().Property(subscription => subscription.UserId).IsRequired();
        // No foreign key to the IAM context: bounded contexts reference each other by identifier only
        builder.Entity<Subscription>().HasIndex(subscription => subscription.UserId).IsUnique();
        builder.Entity<Subscription>().Property(subscription => subscription.PlanCode)
            .HasConversion(code => code.ToCode(), value => PlanCodeExtensions.ToPlanCode(value)!.Value)
            .IsRequired()
            .HasMaxLength(32);
        builder.Entity<Subscription>().Property(subscription => subscription.BillingCycle)
            .HasConversion(cycle => cycle.ToCycleName(),
                value => BillingCycleExtensions.ToBillingCycle(value)!.Value)
            .IsRequired()
            .HasMaxLength(16);
        builder.Entity<Subscription>().Property(subscription => subscription.Status)
            .HasConversion(status => status.ToString().ToUpperInvariant(),
                value => Enum.Parse<ESubscriptionStatus>(value, true))
            .IsRequired()
            .HasMaxLength(16);
        builder.Entity<Subscription>().Ignore(subscription => subscription.Period);
        builder.Entity<Subscription>()
            .HasOne<Plan>()
            .WithMany()
            .HasForeignKey(subscription => subscription.PlanCode);

        // Payment entity, keyed by the reference the provider echoes back
        builder.Entity<Payment>().HasKey(payment => payment.Reference);
        builder.Entity<Payment>().Property(payment => payment.Reference).IsRequired().HasMaxLength(41);
        builder.Entity<Payment>().Property(payment => payment.UserId).IsRequired();
        builder.Entity<Payment>().HasIndex(payment => payment.UserId);
        builder.Entity<Payment>().Property(payment => payment.PlanCode)
            .HasConversion(code => code.ToCode(), value => PlanCodeExtensions.ToPlanCode(value)!.Value)
            .IsRequired()
            .HasMaxLength(32);
        builder.Entity<Payment>().Property(payment => payment.BillingCycle)
            .HasConversion(cycle => cycle.ToCycleName(),
                value => BillingCycleExtensions.ToBillingCycle(value)!.Value)
            .IsRequired()
            .HasMaxLength(16);
        builder.Entity<Payment>().Property(payment => payment.Status)
            .HasConversion(status => status.ToString().ToUpperInvariant(),
                value => Enum.Parse<EPaymentStatus>(value, true))
            .IsRequired()
            .HasMaxLength(16);
        builder.Entity<Payment>().Property(payment => payment.Amount).HasPrecision(10, 2).IsRequired();
        builder.Entity<Payment>().Property(payment => payment.AttemptedAt).HasColumnType("datetime(6)");
        builder.Entity<Payment>().Property(payment => payment.ProviderPaymentId).HasMaxLength(40);
        builder.Entity<Payment>().HasIndex(payment => payment.ProviderPaymentId);
        builder.Entity<Payment>().Ignore(payment => payment.Currency);
        builder.Entity<Payment>().Ignore(payment => payment.IsPending);
        builder.Entity<Payment>().Property(payment => payment.SubscriptionId)
            .HasConversion(new StronglyTypedIdConverter<SubscriptionId, long>(id => id.Value,
                value => new SubscriptionId(value)));
        builder.Entity<Payment>()
            .HasOne(payment => payment.Subscription)
            .WithMany()
            .HasForeignKey(payment => payment.SubscriptionId);
        builder.Entity<Payment>()
            .HasOne<Plan>()
            .WithMany()
            .HasForeignKey(payment => payment.PlanCode);
    }
}
