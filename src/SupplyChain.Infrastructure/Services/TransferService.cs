using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;
using SupplyChain.Domain.Entities;
using SupplyChain.Domain.Enums;
using SupplyChain.Infrastructure.Persistence;

namespace SupplyChain.Infrastructure.Services;

public class TransferService : ITransferService
{
    private readonly SupplyChainDbContext _context;
    private readonly IMapper _mapper;

    public TransferService(SupplyChainDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductTransferDto> CreateTransferAsync(
        Guid productId, Guid sourceWarehouseId, Guid destWarehouseId,
        int quantity, string notes, CancellationToken ct = default)
    {
        var sourceInv = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == sourceWarehouseId, ct)
            ?? throw new InvalidOperationException("No stock found in source warehouse for this product.");

        if (sourceInv.Quantity < quantity)
            throw new InvalidOperationException($"Insufficient stock. Available: {sourceInv.Quantity}");

        sourceInv.Quantity -= quantity;
        sourceInv.LastUpdated = DateTime.UtcNow;

        var destInv = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == destWarehouseId, ct);

        if (destInv is null)
        {
            destInv = new Domain.Entities.Inventory
            {
                ProductId = productId,
                WarehouseId = destWarehouseId,
                Quantity = quantity,
                LastUpdated = DateTime.UtcNow
            };
            _context.Inventories.Add(destInv);
        }
        else
        {
            destInv.Quantity += quantity;
            destInv.LastUpdated = DateTime.UtcNow;
        }

        var transfer = new ProductTransfer
        {
            ProductId = productId,
            SourceWarehouseId = sourceWarehouseId,
            DestWarehouseId = destWarehouseId,
            Quantity = quantity,
            Status = TransferStatus.Completed,
            Notes = notes,
            TransferDate = DateTime.UtcNow
        };

        _context.ProductTransfers.Add(transfer);
        await _context.SaveChangesAsync(ct);

        await _context.Entry(transfer).Reference(t => t.Product).LoadAsync(ct);
        await _context.Entry(transfer).Reference(t => t.SourceWarehouse).LoadAsync(ct);
        await _context.Entry(transfer).Reference(t => t.DestWarehouse).LoadAsync(ct);

        return _mapper.Map<ProductTransferDto>(transfer);
    }
}
