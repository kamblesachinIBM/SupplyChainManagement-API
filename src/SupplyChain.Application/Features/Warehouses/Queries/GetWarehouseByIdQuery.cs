using AutoMapper;
using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Warehouses.Queries;

public record GetWarehouseByIdQuery(Guid Id) : IRequest<WarehouseDto?>;

public class GetWarehouseByIdQueryHandler : IRequestHandler<GetWarehouseByIdQuery, WarehouseDto?>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetWarehouseByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<WarehouseDto?> Handle(GetWarehouseByIdQuery request, CancellationToken ct)
    {
        var warehouse = await _uow.Warehouses.GetByIdAsync(request.Id);
        return warehouse is null ? null : _mapper.Map<WarehouseDto>(warehouse);
    }
}
