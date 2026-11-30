using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class EstimateCampaignYieldCommandFromResourceAssembler
{
    public static EstimateCampaignYieldCommand ToCommandFromResource(long id, EstimateCampaignYieldResource r) => new(id, r.ExpectedYield, r.ActualYield);
}
