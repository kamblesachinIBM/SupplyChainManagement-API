using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.Application.Features.StockLevels.Queries;

public record GetStockLevelsQuery : IRequest<IEnumerable<StockLevelDto>>;

public class GetStockLevelsQueryHandler : IRequestHandler<GetStockLevelsQuery, IEnumerable<StockLevelDto>>
{
    private readonly IQueryService _queries;

    public GetStockLevelsQueryHandler(IQueryService queries) => _queries = queries;

    public async Task<IEnumerable<StockLevelDto>> Handle(GetStockLevelsQuery request, CancellationToken ct) =>
        await _queries.GetStockLevelsAsync();
}

public record GetLowStockQuery(int Threshold = 10) : IRequest<IEnumerable<StockLevelDto>>;

public class GetLowStockQueryHandler : IRequestHandler<GetLowStockQuery, IEnumerable<StockLevelDto>>
{
    private readonly IQueryService _queries;

    public GetLowStockQueryHandler(IQueryService queries) => _queries = queries;

    public async Task<IEnumerable<StockLevelDto>> Handle(GetLowStockQuery request, CancellationToken ct) =>
        await _queries.GetStockLevelsAsync(lowStockThreshold: request.Threshold);
}
