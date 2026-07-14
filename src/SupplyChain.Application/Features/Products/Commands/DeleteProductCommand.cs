using MediatR;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Products.Commands;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public DeleteProductCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(request.Id);
        if (product is null) return false;

        _uow.Products.Delete(product);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
