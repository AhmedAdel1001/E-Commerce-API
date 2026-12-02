using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts;

public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    Task<TEntity?> GetByIdAsync(TKey id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdWithSpecAsync(ISpecification<TEntity> spec);
    Task<IEnumerable<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity> spec);
    Task<int> GetCountAsync(ISpecification<TEntity> spec);
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}
