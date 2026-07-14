using AutoMapper;
using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Warehouses.Queries;

public record GetWarehousesQuery : IRequest<IEnumerable<WarehouseDto>>;

public class GetWarehousesQueryHandler : IRequestHandler<GetWarehousesQuery, IEnumerable<WarehouseDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetWarehousesQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<WarehouseDto>> Handle(GetWarehousesQuery request, CancellationToken ct)
    {
        var warehouses = await _uow.Warehouses.GetAllAsync();
        return _mapper.Map<IEnumerable<WarehouseDto>>(warehouses);
    }
}
