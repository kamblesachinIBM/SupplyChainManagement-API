using Microsoft.EntityFrameworkCore;
using SupplyChain.Domain.Entities;

namespace SupplyChain.Infrastructure.Persistence;

public class SupplyChainDbContext : DbContext
{
    public SupplyChainDbContext(DbContextOptions<SupplyChainDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<ProductTransfer> ProductTransfers => Set<ProductTransfer>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupplyChainDbContext).Assembly);
    }
}
