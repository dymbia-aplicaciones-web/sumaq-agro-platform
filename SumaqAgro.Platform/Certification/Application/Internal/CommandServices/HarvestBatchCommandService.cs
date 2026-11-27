using SumaqAgro.Platform.Certification.Domain.Model;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Certification.Domain.Repositories;
using SumaqAgro.Platform.Certification.Application.CommandServices;
using SumaqAgro.Platform.Certification.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Certification.Application.Internal.CommandServices;

public sealed class HarvestBatchCommandService(IHarvestBatchRepository batches, IExternalProfilesService profiles, IUnitOfWork work, TimeProvider time) : IHarvestBatchCommandService
{
    public async Task<Result<HarvestBatch>> Handle(RegisterHarvestBatchCommand command, CancellationToken ct)
    {
        try
        {
            var batch = new HarvestBatch(command.Code, command.CooperativeId, command.MemberId, command.PlotId, command.CropType, command.HarvestedOn, time.GetUtcNow());
            if (!await profiles.MemberBelongsToCooperative(batch.CooperativeId, batch.MemberId, ct)) return CertificationResults.Fail<HarvestBatch>(CertificationError.MemberNotInCooperative);
            if (await batches.ExistsByBatchCode(batch.BatchCode, ct)) return CertificationResults.Fail<HarvestBatch>(CertificationError.DuplicateBatch);
            await batches.AddAsync(batch, ct);
            return await CertificationResults.Save(batch, work, CertificationError.DuplicateBatch, ct);
        }
        catch (ArgumentException) { return CertificationResults.Fail<HarvestBatch>(CertificationError.InvalidData); }
    }
    public Task<Result<HarvestBatch>> Handle(WeighHarvestBatchCommand c, CancellationToken ct) => Update(c.Id, b => b.Weigh(c.Gross, c.Tare), ct);
    public Task<Result<HarvestBatch>> Handle(ExtractRepresentativeSampleCommand c, CancellationToken ct) => Update(c.Id, b => b.Sample(c.Identifier, c.Weight), ct);
    public Task<Result<HarvestBatch>> Handle(GradePotatoCalibersCommand c, CancellationToken ct) => Update(c.Id, b => b.GradePotato(c.Distribution), ct);
    public Task<Result<HarvestBatch>> Handle(CupCoffeeCommand c, CancellationToken ct) => Update(c.Id, b => b.CupCoffee(c.Scores, c.FermentDefect), ct);
    private async Task<Result<HarvestBatch>> Update(long id, Action<HarvestBatch> apply, CancellationToken ct)
    {
        var batch = await batches.FindByIdAsync(id, ct);
        if (batch is null) return CertificationResults.Fail<HarvestBatch>(CertificationError.HarvestBatchNotFound);
        try { apply(batch); }
        catch (ArgumentException) { return CertificationResults.Fail<HarvestBatch>(CertificationError.BatchRuleViolation); }
        catch (InvalidOperationException) { return CertificationResults.Fail<HarvestBatch>(CertificationError.BatchRuleViolation); }
        return await CertificationResults.Save(batch, work, CertificationError.DuplicateBatch, ct);
    }
}
