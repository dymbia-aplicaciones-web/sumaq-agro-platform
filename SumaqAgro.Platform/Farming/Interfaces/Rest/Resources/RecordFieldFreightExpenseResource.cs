using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record RecordFieldFreightExpenseResource(
    [param: Required(ErrorMessage = "Required")] [param: StringLength(120, ErrorMessage = "StringLength")] string Route,
    [param: Range(typeof(decimal), "0.00000001", "9999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal Cost,
    [param: Required(ErrorMessage = "Required")] DateOnly? ExpenseDate,
    [param: StringLength(64, ErrorMessage = "StringLength")] string? ClientSyncId = null);
