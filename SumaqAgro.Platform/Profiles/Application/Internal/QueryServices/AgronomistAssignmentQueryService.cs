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
public class AgronomistAssignmentQueryService(
    IAgronomistAssignmentRepository agronomistAssignmentRepository)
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
        return await agronomistAssignmentRepository.FindByProducerUserIdAsync(query.ProducerUserId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AgronomistAssignment?> Handle(GetAgronomistAssignedToPlotQuery query,
        CancellationToken cancellationToken) =>
        await agronomistAssignmentRepository.FindActiveByPlotIdAsync(query.PlotId, cancellationToken);
}
