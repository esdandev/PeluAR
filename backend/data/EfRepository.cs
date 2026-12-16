using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Common;

namespace PeluAR.Data;

internal sealed class EfRepository<T>(PeluARDbContext context) : IRepository<T> where T : class
{
    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Set<T>().FindAsync([id], cancellationToken);
    }

    public async Task<T?> GetByIdWithIncludesAsync(Guid id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
    {
        var query = context.Set<T>().AsQueryable();
        foreach (var include in includes) query = query.Include(include);
        return await query.SingleOrDefaultAsync(x => EF.Property<Guid>(x, "Id") == id, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
    {
        var query = context.Set<T>().AsNoTracking();
        foreach (var include in includes) query = query.Include(include);
        if (predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ListTrackedAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        var query = context.Set<T>().AsQueryable();
        if (predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ListPageAsync<TKey>(Expression<Func<T, bool>> predicate, Expression<Func<T, TKey>> orderBy, Expression<Func<T, Guid>> thenBy, int offset, int limit, CancellationToken cancellationToken = default, bool descending = false)
    {
        var query = context.Set<T>().AsNoTracking().Where(predicate);
        return await (descending ? query.OrderByDescending(orderBy).ThenByDescending(thenBy) : query.OrderBy(orderBy).ThenBy(thenBy)).Skip(offset).Take(limit).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await context.Set<T>().AddAsync(entity, cancellationToken);
    }

    public void Remove(T entity)
    {
        context.Set<T>().Remove(entity);
    }
}
