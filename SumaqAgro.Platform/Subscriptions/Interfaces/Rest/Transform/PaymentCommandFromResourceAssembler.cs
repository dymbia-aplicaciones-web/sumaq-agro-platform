using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="CheckoutResource" /> into a
///     <see cref="PaymentCommand" />.
/// </summary>
public static class PaymentCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="userId">The IAM account that pays.</param>
    /// <param name="roleName">The role of the account.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="PaymentCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the plan or the billing cycle is not supported.</exception>
    public static PaymentCommand ToCommandFromResource(long userId, string roleName, CheckoutResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        var planCode = PlanCodeExtensions.ToPlanCode(resource.PlanCode)
                       ?? throw new ArgumentException("The plan is not supported.", nameof(resource));
        var billingCycle = BillingCycleExtensions.ToBillingCycle(resource.BillingCycle)
                           ?? throw new ArgumentException("The billing cycle is not supported.",
                               nameof(resource));
        var outcome = resource.SimulatedOutcome is null
            ? EPaymentStatus.Completed
            : Enum.Parse<EPaymentStatus>(resource.SimulatedOutcome, true);

        return new PaymentCommand(userId, roleName, planCode, billingCycle, outcome);
    }
}
