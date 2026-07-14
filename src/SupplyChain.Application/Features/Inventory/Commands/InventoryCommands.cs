using AutoMapper;
using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;
using SupplyChain.Domain.Entities;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Inventory.Commands;

public record CreateInventoryCommand(Guid ProductId, Guid WarehouseId, int Quantity) : IRequest<bool>;

public class CreateInventoryCommandHandler : IRequestHandler<CreateInventoryCommand, bool>
{
    private readonly IInventoryService _inventoryService;

    public CreateInventoryCommandHandler(IInventoryService inventoryService) => _inventoryService = inventoryService;

    public async Task<bool> Handle(CreateInventoryCommand request, CancellationToken ct) =>
        await _inventoryService.UpsertInventoryAsync(request.ProductId, request.WarehouseId, request.Quantity, ct);
}

public record UpdateInventoryCommand(Guid Id, int Quantity) : IRequest<bool>;

public class UpdateInventoryCommandHandler : IRequestHandler<UpdateInventoryCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public UpdateInventoryCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<bool> Handle(UpdateInventoryCommand request, CancellationToken ct)
    {
        var inventory = await _uow.Inventories.GetByIdAsync(request.Id);
        if (inventory is null) return false;

        inventory.Quantity = request.Quantity;
        inventory.LastUpdated = DateTime.UtcNow;
        inventory.UpdatedAt = DateTime.UtcNow;

        _uow.Inventories.Update(inventory);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
