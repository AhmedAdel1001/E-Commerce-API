using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> CompleteAsync();
}
