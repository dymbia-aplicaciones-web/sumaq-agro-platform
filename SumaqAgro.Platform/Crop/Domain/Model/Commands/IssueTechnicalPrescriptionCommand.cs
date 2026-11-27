namespace SumaqAgro.Platform.Crop.Domain.Model.Commands;
public record IssueTechnicalPrescriptionCommand(long PestReportId,long AgronomistId,string Product,string Dosage,string Instructions,DateOnly ApplicationDate);
