using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports) => _reports = reports;

    /// <summary>Inventory report. format=pdf|excel</summary>
    [HttpGet("inventory")]
    public async Task<IActionResult> Inventory(
        [FromQuery] string format = "pdf",
        [FromQuery] Guid? warehouseId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        if (format.Equals("excel", StringComparison.OrdinalIgnoreCase))
        {
            var bytes = await _reports.GenerateInventoryExcelAsync(warehouseId, startDate, endDate);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "inventory.xlsx");
        }
        else
        {
            var bytes = await _reports.GenerateInventoryPdfAsync(warehouseId, startDate, endDate);
            return File(bytes, "application/pdf", "inventory.pdf");
        }
    }

    /// <summary>Transfer history report. format=pdf|excel</summary>
    [HttpGet("transfers")]
    public async Task<IActionResult> Transfers(
        [FromQuery] string format = "pdf",
        [FromQuery] Guid? warehouseId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        if (format.Equals("excel", StringComparison.OrdinalIgnoreCase))
        {
            var bytes = await _reports.GenerateTransferExcelAsync(warehouseId, startDate, endDate);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "transfers.xlsx");
        }
        else
        {
            var bytes = await _reports.GenerateTransferPdfAsync(warehouseId, startDate, endDate);
            return File(bytes, "application/pdf", "transfers.pdf");
        }
    }

    /// <summary>Low stock alert report. format=pdf|excel</summary>
    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock(
        [FromQuery] string format = "pdf",
        [FromQuery] int threshold = 10)
    {
        if (format.Equals("excel", StringComparison.OrdinalIgnoreCase))
        {
            var bytes = await _reports.GenerateLowStockExcelAsync(threshold);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "low-stock.xlsx");
        }
        else
        {
            var bytes = await _reports.GenerateLowStockPdfAsync(threshold);
            return File(bytes, "application/pdf", "low-stock.pdf");
        }
    }
}
