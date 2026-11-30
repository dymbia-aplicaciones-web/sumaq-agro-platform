using System.Linq.Expressions;

using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Microsoft.EntityFrameworkCore;

namespace SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Base repository for all repositories
/// </summary>
/// <remarks>
///     This class is used to define the basic CRUD operations for all repositories.
///     This class implements the IBaseRepository interface.
/// </remarks>
/// <typeparam name="TEntity">
///     The entity type for the repository
/// </typeparam>
public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    protected readonly AppDbContext Context;

    /// <summary>
    ///     Default constructor for the base repository
    /// </summary>
    protected BaseRepository(AppDbContext context)
    {
        Context = context;
    }

    // inheritedDoc
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
    }

    // inheritedDoc
    public async Task<TEntity?> FindByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>().FindAsync(new object[] { ConvertId(id) }, cancellationToken);
    }

    // inheritedDoc
    public async Task<TEntity?> FindByIdAsNoTrackingAsync(long id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(IdPredicate(id), cancellationToken);
    }

    // inheritedDoc
    public void Update(TEntity entity)
    {
        Context.Set<TEntity>().Update(entity);
    }

    // inheritedDoc
    public void Remove(TEntity entity)
    {
        Context.Set<TEntity>().Remove(entity);
    }

    // inheritedDoc
    public async Task<IEnumerable<TEntity>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>().ToListAsync(cancellationToken);
    }

    // inheritedDoc
    public async Task<IEnumerable<TEntity>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    private object ConvertId(long id)
    {
        var property = Context.Model.FindEntityType(typeof(TEntity))!.FindPrimaryKey()!.Properties.Single();
        return property.GetTypeMapping().Converter?.ConvertFromProvider(id) ?? id;
    }

    private Expression<Func<TEntity, bool>> IdPredicate(long id)
    {
        var property = Context.Model.FindEntityType(typeof(TEntity))!.FindPrimaryKey()!.Properties.Single();
        var entity = Expression.Parameter(typeof(TEntity), "entity");
        var key = Expression.Call(typeof(EF), nameof(EF.Property), [property.ClrType], entity,
            Expression.Constant(property.Name));
        return Expression.Lambda<Func<TEntity, bool>>(
            Expression.Equal(key, Expression.Constant(ConvertId(id), property.ClrType)), entity);
    }
}
