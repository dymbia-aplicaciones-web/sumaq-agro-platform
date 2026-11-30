using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record RecordInputExpenseResource(
    [param: Required(ErrorMessage = "Required")] [param: StringLength(120, ErrorMessage = "StringLength")] string InputName,
    [param: Range(typeof(decimal), "0.00000001", "9999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal Quantity,
    [param: Range(typeof(decimal), "0.00000001", "9999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal UnitPrice,
    [param: Required(ErrorMessage = "Required")] DateOnly? ExpenseDate,
    [param: StringLength(64, ErrorMessage = "StringLength")] string? ClientSyncId = null);
