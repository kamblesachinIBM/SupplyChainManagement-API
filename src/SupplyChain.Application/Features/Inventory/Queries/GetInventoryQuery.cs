using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.Application.Features.Inventory.Queries;

public record GetInventoryQuery : IRequest<IEnumerable<InventoryDto>>;

public class GetInventoryQueryHandler : IRequestHandler<GetInventoryQuery, IEnumerable<InventoryDto>>
{
    private readonly IQueryService _queries;

    public GetInventoryQueryHandler(IQueryService queries) => _queries = queries;

    public async Task<IEnumerable<InventoryDto>> Handle(GetInventoryQuery request, CancellationToken ct) =>
        await _queries.GetInventoryAsync();
}

public record GetInventoryByWarehouseQuery(Guid WarehouseId) : IRequest<IEnumerable<InventoryDto>>;

public class GetInventoryByWarehouseQueryHandler : IRequestHandler<GetInventoryByWarehouseQuery, IEnumerable<InventoryDto>>
{
    private readonly IQueryService _queries;

    public GetInventoryByWarehouseQueryHandler(IQueryService queries) => _queries = queries;

    public async Task<IEnumerable<InventoryDto>> Handle(GetInventoryByWarehouseQuery request, CancellationToken ct) =>
        await _queries.GetInventoryAsync(request.WarehouseId);
}
