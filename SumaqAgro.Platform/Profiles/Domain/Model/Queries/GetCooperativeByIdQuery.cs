namespace SumaqAgro.Platform.Profiles.Domain.Model.Queries;

/// <summary>
///     Query to get a cooperative by its identifier.
/// </summary>
/// <param name="CooperativeId">The identifier of the cooperative to find.</param>
public record GetCooperativeByIdQuery(long CooperativeId);
