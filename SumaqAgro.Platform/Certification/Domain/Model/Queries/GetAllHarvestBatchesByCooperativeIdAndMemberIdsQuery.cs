namespace SumaqAgro.Platform.Certification.Domain.Model.Queries;

public sealed record GetAllHarvestBatchesByCooperativeIdAndMemberIdsQuery(long CooperativeId, IReadOnlyCollection<long> MemberIds);
