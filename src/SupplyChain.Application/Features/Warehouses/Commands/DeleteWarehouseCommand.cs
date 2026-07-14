using MediatR;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Warehouses.Commands;

public record DeleteWarehouseCommand(Guid Id) : IRequest<bool>;

public class DeleteWarehouseCommandHandler : IRequestHandler<DeleteWarehouseCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public DeleteWarehouseCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<bool> Handle(DeleteWarehouseCommand request, CancellationToken ct)
    {
        var warehouse = await _uow.Warehouses.GetByIdAsync(request.Id);
        if (warehouse is null) return false;

        _uow.Warehouses.Delete(warehouse);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
