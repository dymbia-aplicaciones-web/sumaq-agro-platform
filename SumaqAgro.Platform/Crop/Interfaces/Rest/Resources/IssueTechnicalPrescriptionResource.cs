using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Crop.Interfaces.Rest.Resources;
public record IssueTechnicalPrescriptionResource(
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long PestReportId,
    [param: Range(1,long.MaxValue,ErrorMessage="Range")] long AgronomistId,
    [param: Required(ErrorMessage="Required")] string Product,
    [param: Required(ErrorMessage="Required")] string Dosage,
    [param: Required(ErrorMessage="Required")] string Instructions,
    [param: Required(ErrorMessage="Required")] DateOnly? ApplicationDate);
