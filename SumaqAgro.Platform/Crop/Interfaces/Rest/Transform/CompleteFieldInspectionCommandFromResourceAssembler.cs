using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class CompleteFieldInspectionCommandFromResourceAssembler
{
    public static CompleteFieldInspectionCommand ToCommandFromResource(long id,CompleteFieldInspectionResource r) => new(id,r.Findings);
}
