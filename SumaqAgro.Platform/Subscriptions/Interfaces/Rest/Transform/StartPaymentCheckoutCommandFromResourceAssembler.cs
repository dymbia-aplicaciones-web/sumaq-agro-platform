using SumaqAgro.Platform.Subscriptions.Domain.Model.Commands;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="StartPaymentCheckoutResource" /> into a
///     <see cref="StartPaymentCheckoutCommand" />.
/// </summary>
public static class StartPaymentCheckoutCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the resource to a command.
    /// </summary>
    /// <param name="userId">The IAM account that pays.</param>
    /// <param name="resource">The resource to convert. Must not be null.</param>
    /// <returns>A new <see cref="StartPaymentCheckoutCommand" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the resource is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the plan or the billing cycle is not supported.</exception>
    public static StartPaymentCheckoutCommand ToCommandFromResource(long userId,
        StartPaymentCheckoutResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        var planCode = PlanCodeExtensions.ToPlanCode(resource.PlanCode)
                       ?? throw new ArgumentException("The plan is not supported.", nameof(resource));
        var billingCycle = BillingCycleExtensions.ToBillingCycle(resource.BillingCycle)
                           ?? throw new ArgumentException("The billing cycle is not supported.",
                               nameof(resource));

        return new StartPaymentCheckoutCommand(userId, planCode, billingCycle);
    }
}
