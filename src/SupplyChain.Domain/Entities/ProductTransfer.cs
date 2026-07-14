using SupplyChain.Domain.Common;
using SupplyChain.Domain.Enums;

namespace SupplyChain.Domain.Entities;

public class ProductTransfer : BaseEntity
{
    public Guid ProductId { get; set; }
    public Guid SourceWarehouseId { get; set; }
    public Guid DestWarehouseId { get; set; }
    public int Quantity { get; set; }
    public DateTime TransferDate { get; set; } = DateTime.UtcNow;
    public TransferStatus Status { get; set; } = TransferStatus.Completed;
    public string Notes { get; set; } = string.Empty;

    // Navigation
    public Product Product { get; set; } = null!;
    public Warehouse SourceWarehouse { get; set; } = null!;
    public Warehouse DestWarehouse { get; set; } = null!;
}
