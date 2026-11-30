using System.ComponentModel.DataAnnotations;
namespace SumaqAgro.Platform.Farming.Interfaces.Rest.Resources;
public record RecordDailyLaborExpenseResource(
    [param: Required(ErrorMessage = "Required")] [param: StringLength(120, ErrorMessage = "StringLength")] string Activity,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] int Workers,
    [param: Range(1, long.MaxValue, ErrorMessage = "Range")] int Days,
    [param: Range(typeof(decimal), "0.00000001", "9999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "Range")] decimal DailyWage,
    [param: Required(ErrorMessage = "Required")] DateOnly? ExpenseDate,
    [param: StringLength(64, ErrorMessage = "StringLength")] string? ClientSyncId = null);
