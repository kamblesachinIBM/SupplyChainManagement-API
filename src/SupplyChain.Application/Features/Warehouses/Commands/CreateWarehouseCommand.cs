using AutoMapper;
using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Domain.Entities;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Warehouses.Commands;

public record CreateWarehouseCommand(string Name, string Location, int Capacity) : IRequest<WarehouseDto>;

public class CreateWarehouseCommandHandler : IRequestHandler<CreateWarehouseCommand, WarehouseDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateWarehouseCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<WarehouseDto> Handle(CreateWarehouseCommand request, CancellationToken ct)
    {
        var warehouse = new Warehouse
        {
            Name = request.Name,
            Location = request.Location,
            Capacity = request.Capacity
        };

        await _uow.Warehouses.AddAsync(warehouse);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<WarehouseDto>(warehouse);
    }
}
