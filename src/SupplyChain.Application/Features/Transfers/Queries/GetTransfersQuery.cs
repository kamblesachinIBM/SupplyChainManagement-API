using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.Application.Features.Transfers.Queries;

public record GetTransfersQuery : IRequest<IEnumerable<ProductTransferDto>>;

public class GetTransfersQueryHandler : IRequestHandler<GetTransfersQuery, IEnumerable<ProductTransferDto>>
{
    private readonly IQueryService _queries;

    public GetTransfersQueryHandler(IQueryService queries) => _queries = queries;

    public async Task<IEnumerable<ProductTransferDto>> Handle(GetTransfersQuery request, CancellationToken ct) =>
        await _queries.GetTransfersAsync();
}

public record GetTransfersByWarehouseQuery(Guid WarehouseId) : IRequest<IEnumerable<ProductTransferDto>>;

public class GetTransfersByWarehouseQueryHandler : IRequestHandler<GetTransfersByWarehouseQuery, IEnumerable<ProductTransferDto>>
{
    private readonly IQueryService _queries;

    public GetTransfersByWarehouseQueryHandler(IQueryService queries) => _queries = queries;

    public async Task<IEnumerable<ProductTransferDto>> Handle(GetTransfersByWarehouseQuery request, CancellationToken ct) =>
        await _queries.GetTransfersAsync(warehouseId: request.WarehouseId);
}
