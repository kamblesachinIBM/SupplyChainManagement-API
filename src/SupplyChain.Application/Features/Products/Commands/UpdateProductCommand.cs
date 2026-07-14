using MediatR;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Products.Commands;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string SKU,
    string Description,
    string Category,
    decimal UnitPrice,
    string UnitOfMeasure
) : IRequest<bool>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public UpdateProductCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(request.Id);
        if (product is null) return false;

        product.Name = request.Name;
        product.SKU = request.SKU;
        product.Description = request.Description;
        product.Category = request.Category;
        product.UnitPrice = request.UnitPrice;
        product.UnitOfMeasure = request.UnitOfMeasure;
        product.UpdatedAt = DateTime.UtcNow;

        _uow.Products.Update(product);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
