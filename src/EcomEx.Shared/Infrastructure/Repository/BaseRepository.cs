using EcomEx.Shared.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using EcomEx.Shared.Common.Models;

namespace EcomEx.Shared.Infrastructure.Repository;

public class BaseRepository<TEntity, TId, TContext>(TContext context) : IBaseRepository<TEntity, TId>
    where TEntity : BaseEntity<TId>
    where TContext : DbContext
{
    protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();

    public virtual async Task AddAsync(TEntity entity) =>
        await DbSet.AddAsync(entity);

    public virtual async Task AddRangeAsync(IEnumerable<TEntity> entities) =>
        await DbSet.AddRangeAsync(entities);

    public virtual void Update(TEntity entity) =>
        DbSet.Update(entity);

    public virtual void Remove(TEntity entity) =>
        DbSet.Remove(entity);

    public virtual void RemoveRange(IEnumerable<TEntity> entities) =>
        DbSet.RemoveRange(entities);
    
    public virtual void SoftDelete(TEntity entity)
    {
         // Assuming Shadow Property "IsDeleted" exists.
         // context is available.
         context.Entry(entity).Property("IsDeleted").CurrentValue = true;
         // Audit "DeletedDate"
         context.Entry(entity).Property("DeletedDate").CurrentValue = DateTime.UtcNow;
    }

    public virtual async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate) =>
        await DbSet.FirstOrDefaultAsync(predicate);

    public virtual async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate) =>
        await DbSet.Where(predicate).ToListAsync();

    public virtual async Task<TEntity?> GetByIdAsync(TId id) =>
        await DbSet.FindAsync(id);

    public virtual async Task<PagedResult<TEntity>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<TEntity, bool>>? predicate = null,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        var query = DbSet.AsNoTracking();

        if (predicate != null) query = query.Where(predicate);

        query = includeProperties.Aggregate(query, (current, includeProperty)
            => current.Include(includeProperty));

        var count = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<TEntity>(items, count, pageNumber, pageSize);
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync() =>
        await DbSet.AsNoTracking().ToListAsync();
}