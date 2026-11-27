using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class IssueTechnicalPrescriptionCommandFromResourceAssembler
{
    public static IssueTechnicalPrescriptionCommand ToCommandFromResource(IssueTechnicalPrescriptionResource r) => new(r.PestReportId,r.AgronomistId,r.Product,r.Dosage,r.Instructions,r.ApplicationDate!.Value);
}
