using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SupplyChain.Domain.Common;
using SupplyChain.Domain.Interfaces;
using SupplyChain.Infrastructure.Persistence;

namespace SupplyChain.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly SupplyChainDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(SupplyChainDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task<T?> GetByIdAsync(Guid id) =>
        await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        await _dbSet.Where(predicate).ToListAsync();

    public async Task AddAsync(T entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(T entity) =>
        _dbSet.Update(entity);

    public void Delete(T entity) =>
        _dbSet.Remove(entity);
}
