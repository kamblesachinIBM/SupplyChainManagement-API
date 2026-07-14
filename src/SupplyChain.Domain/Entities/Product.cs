using SupplyChain.Domain.Common;

namespace SupplyChain.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;

    // Navigation
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<ProductTransfer> Transfers { get; set; } = new List<ProductTransfer>();
}
