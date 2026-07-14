using AutoMapper;
using MediatR;
using SupplyChain.Application.DTOs;
using SupplyChain.Domain.Entities;
using SupplyChain.Domain.Interfaces;

namespace SupplyChain.Application.Features.Products.Commands;

public record CreateProductCommand(
    string Name,
    string SKU,
    string Description,
    string Category,
    decimal UnitPrice,
    string UnitOfMeasure
) : IRequest<ProductDto>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var product = new Product
        {
            Name = request.Name,
            SKU = request.SKU,
            Description = request.Description,
            Category = request.Category,
            UnitPrice = request.UnitPrice,
            UnitOfMeasure = request.UnitOfMeasure
        };

        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<ProductDto>(product);
    }
}
