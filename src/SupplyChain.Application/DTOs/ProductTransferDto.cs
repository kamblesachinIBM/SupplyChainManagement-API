using SupplyChain.Domain.Enums;

namespace SupplyChain.Application.DTOs;

public class ProductTransferDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid SourceWarehouseId { get; set; }
    public string SourceWarehouseName { get; set; } = string.Empty;
    public Guid DestWarehouseId { get; set; }
    public string DestWarehouseName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime TransferDate { get; set; }
    public TransferStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
}
