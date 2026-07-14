using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SupplyChain.Domain.Entities;
using SupplyChain.Domain.Enums;

namespace SupplyChain.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<SupplyChainDbContext>();
        await ctx.Database.MigrateAsync();

        if (await ctx.Users.AnyAsync()) return; // already seeded

        // ── Users ──
        var adminUser = new User
        {
            Username = "admin",
            Email = "admin@supplychain.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin
        };
        var managerUser = new User
        {
            Username = "manager",
            Email = "manager@supplychain.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager@123"),
            Role = UserRole.Manager
        };
        ctx.Users.AddRange(adminUser, managerUser);

        // ── Warehouses ──
        var warehouseA = new Warehouse { Name = "Warehouse A", Location = "New York, NY", Capacity = 5000 };
        var warehouseB = new Warehouse { Name = "Warehouse B", Location = "Los Angeles, CA", Capacity = 3000 };
        ctx.Warehouses.AddRange(warehouseA, warehouseB);

        // ── Products ──
        var p1 = new Product { Name = "Laptop Pro 15", SKU = "LAP-001", Category = "Electronics", UnitPrice = 1299.99m, UnitOfMeasure = "Unit", Description = "15-inch professional laptop" };
        var p2 = new Product { Name = "Wireless Mouse", SKU = "MSE-001", Category = "Electronics", UnitPrice = 29.99m, UnitOfMeasure = "Unit", Description = "Ergonomic wireless mouse" };
        var p3 = new Product { Name = "Office Chair", SKU = "CHR-001", Category = "Furniture", UnitPrice = 349.99m, UnitOfMeasure = "Unit", Description = "Ergonomic office chair" };
        var p4 = new Product { Name = "A4 Paper Ream", SKU = "PAP-001", Category = "Stationery", UnitPrice = 5.99m, UnitOfMeasure = "Ream", Description = "500 sheets A4 paper" };
        var p5 = new Product { Name = "Desk Lamp", SKU = "LMP-001", Category = "Furniture", UnitPrice = 49.99m, UnitOfMeasure = "Unit", Description = "LED desk lamp" };
        ctx.Products.AddRange(p1, p2, p3, p4, p5);

        await ctx.SaveChangesAsync();

        // ── Inventory ──
        ctx.Inventories.AddRange(
            new Domain.Entities.Inventory { ProductId = p1.Id, WarehouseId = warehouseA.Id, Quantity = 50 },
            new Domain.Entities.Inventory { ProductId = p2.Id, WarehouseId = warehouseA.Id, Quantity = 5 },   // low stock
            new Domain.Entities.Inventory { ProductId = p3.Id, WarehouseId = warehouseA.Id, Quantity = 20 },
            new Domain.Entities.Inventory { ProductId = p4.Id, WarehouseId = warehouseB.Id, Quantity = 200 },
            new Domain.Entities.Inventory { ProductId = p5.Id, WarehouseId = warehouseB.Id, Quantity = 3 },   // low stock
            new Domain.Entities.Inventory { ProductId = p1.Id, WarehouseId = warehouseB.Id, Quantity = 15 }
        );

        await ctx.SaveChangesAsync();
    }
}
