using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Domain.Repositories;

namespace SumaqAgro.Platform.Profiles.Application.Internal.QueryServices;

/// <summary>
///     Agronomist assignment query service.
/// </summary>
/// <param name="agronomistAssignmentRepository">The agronomist assignment repository.</param>
/// <param name="producerPlots">The outbound service that lists the plots of a producer.</param>
public class AgronomistAssignmentQueryService(
    IAgronomistAssignmentRepository agronomistAssignmentRepository,
    IProducerPlots producerPlots)
    : IAgronomistAssignmentQueryService
{
    /// <inheritdoc />
    public async Task<AgronomistAssignment?> Handle(GetAgronomistAssignmentByIdQuery query,
        CancellationToken cancellationToken) =>
        await agronomistAssignmentRepository.FindByIdAsNoTrackingAsync(query.AgronomistAssignmentId,
            cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> Handle(GetAllAgronomistAssignmentsQuery query,
        CancellationToken cancellationToken) =>
        await agronomistAssignmentRepository.ListAsNoTrackingAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> Handle(GetAgronomistAssignmentsByCooperativeQuery query,
        CancellationToken cancellationToken) =>
        await agronomistAssignmentRepository.FindByCooperativeIdAsync(query.CooperativeId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> Handle(GetAgronomistAssignmentsByPlotIdQuery query,
        CancellationToken cancellationToken) =>
        await agronomistAssignmentRepository.FindByPlotIdAsync(query.PlotId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> Handle(
        GetAgronomistAssignmentsByAgronomistUserIdQuery query, CancellationToken cancellationToken) =>
        await agronomistAssignmentRepository.FindByAgronomistUserIdAsync(query.AgronomistUserId, cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<AgronomistAssignment>> Handle(GetAgronomistAssignmentsByProducerUserIdQuery query,
        CancellationToken cancellationToken)
    {
        var plotIds = await producerPlots.FetchPlotIdsByOwnerUserId(query.ProducerUserId, cancellationToken);
        return plotIds.Count == 0
            ? []
            : await agronomistAssignmentRepository.FindByPlotIdsAsync(plotIds, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AgronomistAssignment?> Handle(GetAgronomistAssignedToPlotQuery query,
        CancellationToken cancellationToken) =>
        await agronomistAssignmentRepository.FindActiveByPlotIdAsync(query.PlotId, cancellationToken);
}
