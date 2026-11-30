using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Farming.Application.CommandServices;
public interface ICampaignLedgerCommandService
{
    Task<Result<CampaignLedger>> Handle(OpenCampaignLedgerCommand command, CancellationToken ct);
    Task<Result<CampaignLedger>> Handle(FreezeCampaignLedgerCommand command, CancellationToken ct);
    Task<Result<CampaignLedger>> Handle(RecordInputExpenseCommand command, CancellationToken ct);
    Task<Result<CampaignLedger>> Handle(RecordDailyLaborExpenseCommand command, CancellationToken ct);
    Task<Result<CampaignLedger>> Handle(RecordFieldFreightExpenseCommand command, CancellationToken ct);
    Task<Result<CampaignLedger>> Handle(EstimateCampaignYieldCommand command, CancellationToken ct);
}
