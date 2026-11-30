using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class RegisterFieldPlotCommandFromResourceAssembler
{
    public static RegisterFieldPlotCommand ToCommandFromResource(long ownerId, RegisterFieldPlotResource r) => new(r.OwnerUserId, r.Name, r.Region, r.AreaHectares!.Value, r.CooperativeId, r.CooperativeMemberId);
}
