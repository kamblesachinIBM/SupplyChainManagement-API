using Microsoft.EntityFrameworkCore;
using SupplyChain.Application.Interfaces;
using SupplyChain.Infrastructure.Persistence;

namespace SupplyChain.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly SupplyChainDbContext _context;

    public InventoryService(SupplyChainDbContext context) => _context = context;

    public async Task<bool> UpsertInventoryAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken ct = default)
    {
        var existing = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == warehouseId, ct);

        if (existing is not null)
        {
            existing.Quantity += quantity;
            existing.LastUpdated = DateTime.UtcNow;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _context.Inventories.Add(new Domain.Entities.Inventory
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = quantity,
                LastUpdated = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync(ct);
        return true;
    }
}
