using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

internal class GenericRepository<TEntity, TKey>(AppDbContext dbContext)
    : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    public async Task<TEntity?> GetByIdAsync(TKey id)
        => await dbContext.Set<TEntity>().FindAsync(id);

    public async Task<IEnumerable<TEntity>> GetAllAsync()
        => await dbContext.Set<TEntity>().AsNoTracking().ToListAsync();

    public async Task<TEntity?> GetByIdWithSpecAsync(ISpecification<TEntity> spec)
        => await ApplySpecification(spec).AsNoTracking().FirstOrDefaultAsync();

    public async Task<IEnumerable<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity> spec)
        => await ApplySpecification(spec).AsNoTracking().ToListAsync();

    public async Task<int> GetCountAsync(ISpecification<TEntity> spec)
        => await ApplySpecification(spec).CountAsync();

    public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);
    public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);
    public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);

    private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity> spec)
        => SpecificationEvaluator<TEntity>.GetQuery(dbContext.Set<TEntity>(), spec);
}
