using SupplyChain.Application.DTOs;

namespace SupplyChain.Application.Interfaces;

/// <summary>
/// Read-side projections for complex queries requiring navigation properties.
/// Implemented in Infrastructure against EF Core.
/// </summary>
public interface IQueryService
{
    Task<IEnumerable<InventoryDto>> GetInventoryAsync(Guid? warehouseId = null);
    Task<IEnumerable<ProductTransferDto>> GetTransfersAsync(Guid? warehouseId = null, DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<StockLevelDto>> GetStockLevelsAsync(int? lowStockThreshold = null);
}
