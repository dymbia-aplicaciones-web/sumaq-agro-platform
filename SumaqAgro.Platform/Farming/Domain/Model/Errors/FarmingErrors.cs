using SumaqAgro.Platform.Shared.Domain.Model.Errors;
namespace SumaqAgro.Platform.Farming.Domain.Model.Errors;
public static class FarmingErrors
{
    public static Error For(FarmingError error) => error switch
    {
        FarmingError.PlotNotFound or FarmingError.CampaignNotFound or FarmingError.LedgerNotFound or FarmingError.MemberNotFound => Error.NotFound("Farming." + error, error.ToString()),
        FarmingError.InvalidData => Error.Validation("Farming.InvalidData", "Invalid farming data."),
        FarmingError.InternalServerError => Error.Failure("Farming.InternalServerError", "The farming operation failed."),
        _ => Error.Conflict("Farming." + error, error.ToString())
    };
}
