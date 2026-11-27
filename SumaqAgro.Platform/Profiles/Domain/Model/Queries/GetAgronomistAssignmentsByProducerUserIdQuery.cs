namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get the assignments covering the plots of a producer.
/// </summary>
/// <param name="ProducerUserId">The IAM account of the plot owner.</param>
public record GetAgronomistAssignmentsByProducerUserIdQuery(long ProducerUserId);
