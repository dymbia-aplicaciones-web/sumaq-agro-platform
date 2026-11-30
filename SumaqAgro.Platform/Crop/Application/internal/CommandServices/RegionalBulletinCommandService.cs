using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using SumaqAgro.Platform.Crop.Application.CommandServices;
using SumaqAgro.Platform.Crop.Domain.Model;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
using SumaqAgro.Platform.Crop.Domain.Model.Commands;
using SumaqAgro.Platform.Crop.Domain.Model.Errors;
using SumaqAgro.Platform.Crop.Domain.Repositories;
using SumaqAgro.Platform.Shared.Application.Model;
using SumaqAgro.Platform.Shared.Domain.Repositories;
namespace SumaqAgro.Platform.Crop.Application.Internal.CommandServices;
public class RegionalBulletinCommandService(IRegionalBulletinRepository repository,IUnitOfWork uow,TimeProvider clock) : IRegionalBulletinCommandService
{
    public async Task<Result<RegionalBulletin>> Handle(PublishRegionalBulletinCommand c,CancellationToken ct)
    {
        try { var entity=new RegionalBulletin(c.AgronomistId,c.Region,c.Title,c.Content,clock.GetUtcNow()); await repository.AddAsync(entity,ct); await uow.CompleteAsync(ct); return Result<RegionalBulletin>.Success(entity); }
        catch(ArgumentException) { return CropResults.Fail<RegionalBulletin>(CropError.InvalidData); }
    }
}
