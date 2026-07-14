using SupplyChain.Domain.Entities;
using SupplyChain.Domain.Interfaces;
using SupplyChain.Infrastructure.Persistence;

namespace SupplyChain.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SupplyChainDbContext _context;

    private IGenericRepository<Product>? _products;
    private IGenericRepository<Warehouse>? _warehouses;
    private IGenericRepository<Inventory>? _inventories;
    private IGenericRepository<ProductTransfer>? _transfers;
    private IGenericRepository<User>? _users;

    public UnitOfWork(SupplyChainDbContext context) => _context = context;

    public IGenericRepository<Product> Products =>
        _products ??= new GenericRepository<Product>(_context);

    public IGenericRepository<Warehouse> Warehouses =>
        _warehouses ??= new GenericRepository<Warehouse>(_context);

    public IGenericRepository<Inventory> Inventories =>
        _inventories ??= new GenericRepository<Inventory>(_context);

    public IGenericRepository<ProductTransfer> Transfers =>
        _transfers ??= new GenericRepository<ProductTransfer>(_context);

    public IGenericRepository<User> Users =>
        _users ??= new GenericRepository<User>(_context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
