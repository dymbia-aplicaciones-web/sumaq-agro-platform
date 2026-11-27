using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Commands;
public record RegisterFieldPlotCommand(long OwnerUserId, string Name, string Region, decimal AreaHectares, long? CooperativeId = null, long? CooperativeMemberId = null);
