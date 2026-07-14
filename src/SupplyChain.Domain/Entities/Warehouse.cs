using SupplyChain.Domain.Common;

namespace SupplyChain.Domain.Entities;

public class Warehouse : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }

    // Navigation
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<ProductTransfer> OutboundTransfers { get; set; } = new List<ProductTransfer>();
    public ICollection<ProductTransfer> InboundTransfers { get; set; } = new List<ProductTransfer>();
}
