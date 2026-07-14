using MediatR;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Warehouses.Commands;

public record UpdateWarehouseCommand(Guid Id, string Name, string Location, int Capacity) : IRequest<bool>;

public class UpdateWarehouseCommandHandler : IRequestHandler<UpdateWarehouseCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public UpdateWarehouseCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<bool> Handle(UpdateWarehouseCommand request, CancellationToken ct)
    {
        var warehouse = await _uow.Warehouses.GetByIdAsync(request.Id);
        if (warehouse is null) return false;

        warehouse.Name = request.Name;
        warehouse.Location = request.Location;
        warehouse.Capacity = request.Capacity;
        warehouse.UpdatedAt = DateTime.UtcNow;

        _uow.Warehouses.Update(warehouse);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
