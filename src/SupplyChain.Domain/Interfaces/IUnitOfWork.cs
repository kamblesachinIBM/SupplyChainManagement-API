using SupplyChain.Domain.Entities;

namespace SupplyChain.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Warehouse> Warehouses { get; }
    IGenericRepository<Inventory> Inventories { get; }
    IGenericRepository<ProductTransfer> Transfers { get; }
    IGenericRepository<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
