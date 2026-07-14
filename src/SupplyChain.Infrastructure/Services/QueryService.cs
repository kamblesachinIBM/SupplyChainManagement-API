using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;
using SupplyChain.Infrastructure.Persistence;

namespace SupplyChain.Infrastructure.Services;

public class QueryService : IQueryService
{
    private readonly SupplyChainDbContext _context;
    private readonly IMapper _mapper;

    public QueryService(SupplyChainDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<InventoryDto>> GetInventoryAsync(Guid? warehouseId = null)
    {
        var query = _context.Inventories
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(i => i.WarehouseId == warehouseId.Value);

        var data = await query.ToListAsync();
        return _mapper.Map<IEnumerable<InventoryDto>>(data);
    }

    public async Task<IEnumerable<ProductTransferDto>> GetTransfersAsync(
        Guid? warehouseId = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.ProductTransfers
            .Include(t => t.Product)
            .Include(t => t.SourceWarehouse)
            .Include(t => t.DestWarehouse)
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(t => t.SourceWarehouseId == warehouseId || t.DestWarehouseId == warehouseId);
        if (startDate.HasValue)
            query = query.Where(t => t.TransferDate >= startDate);
        if (endDate.HasValue)
            query = query.Where(t => t.TransferDate <= endDate);

        var data = await query.OrderByDescending(t => t.TransferDate).ToListAsync();
        return _mapper.Map<IEnumerable<ProductTransferDto>>(data);
    }

    public async Task<IEnumerable<StockLevelDto>> GetStockLevelsAsync(int? lowStockThreshold = null)
    {
        var query = _context.Inventories
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .AsQueryable();

        if (lowStockThreshold.HasValue)
            query = query.Where(i => i.Quantity < lowStockThreshold.Value);

        return await query.Select(i => new StockLevelDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product.Name,
            ProductSKU = i.Product.SKU,
            Category = i.Product.Category,
            WarehouseId = i.WarehouseId,
            WarehouseName = i.Warehouse.Name,
            Quantity = i.Quantity,
            IsLowStock = i.Quantity < (lowStockThreshold ?? 10)
        }).ToListAsync();
    }
}
