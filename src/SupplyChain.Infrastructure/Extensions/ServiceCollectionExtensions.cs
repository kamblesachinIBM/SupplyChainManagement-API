using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupplyChain.Application.Features.Products.Commands;
using SupplyChain.Application.Interfaces;
using SupplyChain.Application.Mappings;
using SupplyChain.Domain.Interfaces;
using SupplyChain.Infrastructure.Persistence;
using SupplyChain.Infrastructure.Repositories;
using SupplyChain.Infrastructure.Services;

namespace SupplyChain.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<SupplyChainDbContext>(opts =>
            opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IQueryService, QueryService>();
        services.AddScoped<ITransferService, TransferService>();
        services.AddScoped<IInventoryService, InventoryService>();

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly));
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddValidatorsFromAssembly(typeof(CreateProductCommand).Assembly);

        return services;
    }
}
