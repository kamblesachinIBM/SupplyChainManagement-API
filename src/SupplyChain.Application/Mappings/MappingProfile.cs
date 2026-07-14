using AutoMapper;
using SupplyChain.Application.DTOs;
using SupplyChain.Domain.Entities;

namespace SupplyChain.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>();
        CreateMap<Warehouse, WarehouseDto>();
        CreateMap<Domain.Entities.Inventory, InventoryDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ProductSKU, o => o.MapFrom(s => s.Product.SKU))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse.Name));
        CreateMap<ProductTransfer, ProductTransferDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.SourceWarehouseName, o => o.MapFrom(s => s.SourceWarehouse.Name))
            .ForMember(d => d.DestWarehouseName, o => o.MapFrom(s => s.DestWarehouse.Name));
    }
}
