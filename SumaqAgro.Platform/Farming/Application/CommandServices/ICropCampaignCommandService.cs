using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Farming.Application.CommandServices;
public interface ICropCampaignCommandService
{
    Task<Result<CropCampaign>> Handle(StartCropCampaignCommand command, CancellationToken ct);
    Task<Result<CropCampaign>> Handle(UpdateCropCampaignCommand command, CancellationToken ct);
    Task<Result<CropCampaign>> Handle(CloseCropCampaignCommand command, CancellationToken ct);
}
