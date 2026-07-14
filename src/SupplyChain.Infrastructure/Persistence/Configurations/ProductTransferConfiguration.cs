using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyChain.Domain.Entities;

namespace SupplyChain.Infrastructure.Persistence.Configurations;

public class ProductTransferConfiguration : IEntityTypeConfiguration<ProductTransfer>
{
    public void Configure(EntityTypeBuilder<ProductTransfer> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Notes).HasMaxLength(1000);

        builder.HasOne(t => t.Product)
            .WithMany(p => p.Transfers)
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.SourceWarehouse)
            .WithMany(w => w.OutboundTransfers)
            .HasForeignKey(t => t.SourceWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.DestWarehouse)
            .WithMany(w => w.InboundTransfers)
            .HasForeignKey(t => t.DestWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
