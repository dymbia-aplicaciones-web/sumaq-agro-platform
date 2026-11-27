using SumaqAgro.Platform.Farming.Domain.Model.Commands;
using SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Transform;
public static class RecordSoilBaselineCommandFromResourceAssembler
{
    public static RecordSoilBaselineCommand ToCommandFromResource(long id, SoilBaselineResource r) => new(id, new Domain.Model.ValueObjects.SoilBaseline(r.Ph!.Value, r.Texture.ToUpperInvariant(), r.OrganicMatterPercentage!.Value, r.RecordedAt!.Value));
}
