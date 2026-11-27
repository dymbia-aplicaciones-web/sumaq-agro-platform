using SumaqAgro.Platform.Subscriptions.Domain.Model.Entities;
using SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Resources;

namespace SumaqAgro.Platform.Subscriptions.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="Plan" /> entity into a <see cref="PlanResource" />.
/// </summary>
public static class PlanResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity to its resource representation.
    /// </summary>
    /// <param name="entity">The entity to convert. Must not be null.</param>
    /// <returns>A <see cref="PlanResource" /> representing the provided plan.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the entity is null.</exception>
    public static PlanResource ToResourceFromEntity(Plan entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new PlanResource(entity.Code.ToCode(), entity.MonthlyPrice, entity.AnnualPrice, "PEN",
            entity.RegisteredPlotLimit, entity.ProducerLimit, entity.SupervisedPlotLimit);
    }
}
