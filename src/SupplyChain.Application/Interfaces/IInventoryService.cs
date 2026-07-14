namespace SupplyChain.Application.Interfaces;

public interface IInventoryService
{
    Task<bool> UpsertInventoryAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken ct = default);
}
