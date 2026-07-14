using SupplyChain.Application.DTOs;

namespace SupplyChain.Application.Interfaces;

public interface ITransferService
{
    Task<ProductTransferDto> CreateTransferAsync(
        Guid productId, Guid sourceWarehouseId, Guid destWarehouseId,
        int quantity, string notes, CancellationToken ct = default);
}
