using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest;
public static class PlanSelectionAccess
{
    public static bool CanSelect(User account, string planCode) =>
        PlanCodeExtensions.ToPlanCode(planCode) is { } plan && account.RoleNames.Contains(plan.ToAllowedRoleName());
}
