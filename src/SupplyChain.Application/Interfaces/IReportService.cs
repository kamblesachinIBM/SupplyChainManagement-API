using SupplyChain.Application.DTOs;

namespace SupplyChain.Application.Interfaces;

public interface IReportService
{
    Task<byte[]> GenerateInventoryPdfAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate);
    Task<byte[]> GenerateInventoryExcelAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate);
    Task<byte[]> GenerateTransferPdfAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate);
    Task<byte[]> GenerateTransferExcelAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate);
    Task<byte[]> GenerateLowStockPdfAsync(int threshold);
    Task<byte[]> GenerateLowStockExcelAsync(int threshold);
}
