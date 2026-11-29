using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

internal class GenericRepository<TEntity, TKey>(AppDbContext dbContext)
    : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    public async Task<TEntity?> GetByIdAsync(TKey id)
    {
        if (typeof(TEntity) == typeof(Product))
        {
            return await dbContext.Set<Product>()
                .Include(p => p.Brand)
                .Include(p => p.Type)
                .FirstOrDefaultAsync(p => p.Id.Equals(id)) as TEntity;
        }

        return await dbContext.Set<TEntity>().FindAsync(id);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        if (typeof(TEntity) == typeof(Product))
        {
            return (IEnumerable<TEntity>)await dbContext.Set<Product>()
                .Include(p => p.Brand)
                .Include(p => p.Type)
                .ToListAsync();
        }

        return await dbContext.Set<TEntity>().ToListAsync();
    }

    public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);
    public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);
    public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);
}
