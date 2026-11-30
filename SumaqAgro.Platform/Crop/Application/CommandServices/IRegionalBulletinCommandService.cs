using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Crop.Application.CommandServices;
public interface IRegionalBulletinCommandService
{
    Task<Result<RegionalBulletin>> Handle(PublishRegionalBulletinCommand c,CancellationToken ct);
}
