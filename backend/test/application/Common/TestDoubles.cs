using System.Data;
using System.Linq.Expressions;
using PeluAR.Application.Common;

namespace PeluAR.Application.Tests.Common;

internal sealed class InMemoryRepository<T>(Func<T, Guid>? idSelector = null) : IRepository<T> where T : class
{
    public List<T> Items { get; } = [];

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = idSelector is null ? null : Items.FirstOrDefault(x => idSelector(x) == id);
        return Task.FromResult(item);
    }

    public Task<T?> GetByIdWithIncludesAsync(Guid id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
    {
        return GetByIdAsync(id, cancellationToken);
    }

    public Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
    {
        IEnumerable<T> query = Items;
        if (predicate is not null) query = query.Where(predicate.Compile());
        return Task.FromResult<IReadOnlyList<T>>(query.ToList());
    }

    public Task<IReadOnlyList<T>> ListTrackedAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        IEnumerable<T> query = Items;
        if (predicate is not null) query = query.Where(predicate.Compile());
        return Task.FromResult<IReadOnlyList<T>>(query.ToList());
    }

    public Task<IReadOnlyList<T>> ListPageAsync<TKey>(Expression<Func<T, bool>> predicate, Expression<Func<T, TKey>> orderBy, Expression<Func<T, Guid>> thenBy, int offset, int limit, CancellationToken cancellationToken = default, bool descending = false)
    {
        var query = Items.Where(predicate.Compile());
        return Task.FromResult<IReadOnlyList<T>>((descending ? query.OrderByDescending(orderBy.Compile()).ThenByDescending(thenBy.Compile()) : query.OrderBy(orderBy.Compile()).ThenBy(thenBy.Compile())).Skip(offset).Take(limit).ToList());
    }

    public Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        Items.Add(entity);
        return Task.CompletedTask;
    }

    public void Remove(T entity)
    {
        Items.Remove(entity);
    }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }
    public int CommitCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(1);
    }

    public Task<IUnitOfWorkTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IUnitOfWorkTransaction>(new FakeTransaction(this));
    }

    private sealed class FakeTransaction(FakeUnitOfWork owner) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            owner.CommitCount++;
            return Task.CompletedTask;
        }

        public Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }
    }
}

internal sealed class FakeCurrentTenant(Guid tenantId) : ICurrentTenant
{
    public Guid TenantId { get; } = tenantId;
}
