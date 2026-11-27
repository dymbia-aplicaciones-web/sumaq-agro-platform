using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Transform;
public static class TechnicalPrescriptionResourceFromEntityAssembler
{
    public static TechnicalPrescriptionResource ToResourceFromEntity(TechnicalPrescription e) => new(e.Id,e.PestReportId,e.PlotId,e.AgronomistId,e.Product,e.Dosage,e.Instructions,e.ApplicationDate,e.Status,e.AppliedAt);
}
