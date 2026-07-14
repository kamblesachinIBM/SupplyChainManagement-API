using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.Application.Features.Transfers.Commands;

public record CreateTransferCommand(
    Guid ProductId,
    Guid SourceWarehouseId,
    Guid DestWarehouseId,
    int Quantity,
    string Notes
) : IRequest<ProductTransferDto>;

public class CreateTransferCommandHandler : IRequestHandler<CreateTransferCommand, ProductTransferDto>
{
    private readonly ITransferService _transferService;

    public CreateTransferCommandHandler(ITransferService transferService) => _transferService = transferService;

    public async Task<ProductTransferDto> Handle(CreateTransferCommand request, CancellationToken ct) =>
        await _transferService.CreateTransferAsync(
            request.ProductId, request.SourceWarehouseId, request.DestWarehouseId,
            request.Quantity, request.Notes, ct);
}
