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
public class AgroclimaticAlertCommandService(IAgroclimaticAlertRepository repository,IUnitOfWork uow) : IAgroclimaticAlertCommandService
{
    public async Task<Result<AgroclimaticAlert>> Handle(IssueAgroclimaticAlertCommand c,CancellationToken ct)
    {
        try { var entity=new AgroclimaticAlert(c.Title,c.Description,c.Severity,c.Region,c.IssuedAt,c.Source); await repository.AddAsync(entity,ct); await uow.CompleteAsync(ct); return Result<AgroclimaticAlert>.Success(entity); }
        catch(ArgumentException) { return CropResults.Fail<AgroclimaticAlert>(CropError.InvalidData); }
        catch(Exception e) when(e is not OperationCanceledException) { return CropResults.Fail<AgroclimaticAlert>(CropError.InternalServerError); }
    }
}
