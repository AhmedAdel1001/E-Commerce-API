using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;

namespace E_Commerce.Infrastructure.Repositories;

internal class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    private readonly Dictionary<string, object> repositories = [];

    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
        where TEntity : BaseEntity<TKey>
    {
        var typeName = typeof(TEntity).Name;
        if (repositories.TryGetValue(typeName, out object? value))
            return (IGenericRepository<TEntity, TKey>)value;

        var Repo = new GenericRepository<TEntity, TKey>(dbContext);
        repositories[typeName] = Repo;
        return Repo;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => dbContext.SaveChangesAsync(ct);
}
