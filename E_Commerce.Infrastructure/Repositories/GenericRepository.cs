using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly AppDbContext _context;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        if (typeof(T) == typeof(Product))
        {
            return (IReadOnlyList<T>)await _context.Set<Product>()
                .Include(p => p.Brand)
                .Include(p => p.Type)
                .AsNoTracking()
                .ToListAsync();
        }

        return await _context.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        if (typeof(T) == typeof(Product))
        {
            return await _context.Set<Product>()
                .Include(p => p.Brand)
                .Include(p => p.Type)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id) as T;
        }

        return await _context.Set<T>().FindAsync(id);
    }
}
