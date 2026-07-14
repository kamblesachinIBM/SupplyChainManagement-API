using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SupplyChain.Application.Interfaces;
using SupplyChain.Infrastructure.Persistence;
using DrawingColor = System.Drawing.Color;

namespace SupplyChain.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly SupplyChainDbContext _context;

    public ReportService(SupplyChainDbContext context)
    {
        _context = context;
        QuestPDF.Settings.License = LicenseType.Community;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    // ───────── INVENTORY ─────────

    public async Task<byte[]> GenerateInventoryPdfAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.Inventories.Include(i => i.Product).Include(i => i.Warehouse).AsQueryable();
        if (warehouseId.HasValue) query = query.Where(i => i.WarehouseId == warehouseId);
        if (startDate.HasValue) query = query.Where(i => i.LastUpdated >= DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc));
        if (endDate.HasValue) query = query.Where(i => i.LastUpdated < DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc));
        var data = await query.OrderBy(i => i.Warehouse.Name).ThenBy(i => i.Product.Name).ToListAsync();

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.Header().Text("Inventory Summary Report").FontSize(18).SemiBold();
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(1); });
                    table.Header(h =>
                    {
                        foreach (var col in new[] { "Product", "SKU", "Warehouse", "Qty" })
                            h.Cell().Background("#3b82d4").Padding(4).Text(col).FontColor("#fff").SemiBold();
                    });
                    foreach (var row in data)
                    {
                        table.Cell().Padding(4).Text(row.Product.Name);
                        table.Cell().Padding(4).Text(row.Product.SKU);
                        table.Cell().Padding(4).Text(row.Warehouse.Name);
                        table.Cell().Padding(4).Text(row.Quantity.ToString());
                    }
                });
                page.Footer().AlignCenter().Text($"Generated {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
            });
        });

        return pdf.GeneratePdf();
    }

    public async Task<byte[]> GenerateInventoryExcelAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.Inventories.Include(i => i.Product).Include(i => i.Warehouse).AsQueryable();
        if (warehouseId.HasValue) query = query.Where(i => i.WarehouseId == warehouseId);
        if (startDate.HasValue) query = query.Where(i => i.LastUpdated >= DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc));
        if (endDate.HasValue) query = query.Where(i => i.LastUpdated < DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc));
        var data = await query.OrderBy(i => i.Warehouse.Name).ThenBy(i => i.Product.Name).ToListAsync();

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Inventory");
        var headers = new[] { "Product", "SKU", "Category", "Warehouse", "Quantity", "Last Updated" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
            ws.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(DrawingColor.SteelBlue);
            ws.Cells[1, i + 1].Style.Font.Color.SetColor(DrawingColor.White);
        }
        int row = 2;
        foreach (var item in data)
        {
            ws.Cells[row, 1].Value = item.Product.Name;
            ws.Cells[row, 2].Value = item.Product.SKU;
            ws.Cells[row, 3].Value = item.Product.Category;
            ws.Cells[row, 4].Value = item.Warehouse.Name;
            ws.Cells[row, 5].Value = item.Quantity;
            ws.Cells[row, 6].Value = item.LastUpdated.ToString("yyyy-MM-dd");
            row++;
        }
        ws.Cells[ws.Dimension.Address].AutoFitColumns();
        return package.GetAsByteArray();
    }

    // ───────── TRANSFERS ─────────

    public async Task<byte[]> GenerateTransferPdfAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.ProductTransfers
            .Include(t => t.Product).Include(t => t.SourceWarehouse).Include(t => t.DestWarehouse).AsQueryable();
        if (warehouseId.HasValue) query = query.Where(t => t.SourceWarehouseId == warehouseId || t.DestWarehouseId == warehouseId);
        if (startDate.HasValue) query = query.Where(t => t.TransferDate >= DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc));
        if (endDate.HasValue) query = query.Where(t => t.TransferDate < DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc));
        var data = await query.OrderByDescending(t => t.TransferDate).ToListAsync();

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.Header().Text("Transfer History Report").FontSize(18).SemiBold();
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(1); c.RelativeColumn(2); c.RelativeColumn(1);
                    });
                    table.Header(h =>
                    {
                        foreach (var col in new[] { "Product", "From", "To", "Qty", "Date", "Status" })
                            h.Cell().Background("#3b82d4").Padding(4).Text(col).FontColor("#fff").SemiBold();
                    });
                    foreach (var row in data)
                    {
                        table.Cell().Padding(3).Text(row.Product.Name);
                        table.Cell().Padding(3).Text(row.SourceWarehouse.Name);
                        table.Cell().Padding(3).Text(row.DestWarehouse.Name);
                        table.Cell().Padding(3).Text(row.Quantity.ToString());
                        table.Cell().Padding(3).Text(row.TransferDate.ToString("yyyy-MM-dd"));
                        table.Cell().Padding(3).Text(row.Status.ToString());
                    }
                });
                page.Footer().AlignCenter().Text($"Generated {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
            });
        });
        return pdf.GeneratePdf();
    }

    public async Task<byte[]> GenerateTransferExcelAsync(Guid? warehouseId, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.ProductTransfers
            .Include(t => t.Product).Include(t => t.SourceWarehouse).Include(t => t.DestWarehouse).AsQueryable();
        if (warehouseId.HasValue) query = query.Where(t => t.SourceWarehouseId == warehouseId || t.DestWarehouseId == warehouseId);
        if (startDate.HasValue) query = query.Where(t => t.TransferDate >= DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc));
        if (endDate.HasValue) query = query.Where(t => t.TransferDate < DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc));
        var data = await query.OrderByDescending(t => t.TransferDate).ToListAsync();

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Transfers");
        var headers = new[] { "Product", "From Warehouse", "To Warehouse", "Quantity", "Transfer Date", "Status", "Notes" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
            ws.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(DrawingColor.SteelBlue);
            ws.Cells[1, i + 1].Style.Font.Color.SetColor(DrawingColor.White);
        }
        int row = 2;
        foreach (var item in data)
        {
            ws.Cells[row, 1].Value = item.Product.Name;
            ws.Cells[row, 2].Value = item.SourceWarehouse.Name;
            ws.Cells[row, 3].Value = item.DestWarehouse.Name;
            ws.Cells[row, 4].Value = item.Quantity;
            ws.Cells[row, 5].Value = item.TransferDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[row, 6].Value = item.Status.ToString();
            ws.Cells[row, 7].Value = item.Notes;
            row++;
        }
        ws.Cells[ws.Dimension.Address].AutoFitColumns();
        return package.GetAsByteArray();
    }

    // ───────── LOW STOCK ─────────

    public async Task<byte[]> GenerateLowStockPdfAsync(int threshold)
    {
        var data = await _context.Inventories
            .Include(i => i.Product).Include(i => i.Warehouse)
            .Where(i => i.Quantity < threshold)
            .OrderBy(i => i.Quantity)
            .ToListAsync();

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.Header().Text($"Low Stock Alert (threshold: {threshold})").FontSize(18).SemiBold();
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(1); });
                    table.Header(h =>
                    {
                        foreach (var col in new[] { "Product", "SKU", "Warehouse", "Qty" })
                            h.Cell().Background("#ef4444").Padding(4).Text(col).FontColor("#fff").SemiBold();
                    });
                    foreach (var row in data)
                    {
                        table.Cell().Padding(4).Text(row.Product.Name);
                        table.Cell().Padding(4).Text(row.Product.SKU);
                        table.Cell().Padding(4).Text(row.Warehouse.Name);
                        table.Cell().Padding(4).Text(row.Quantity.ToString());
                    }
                });
                page.Footer().AlignCenter().Text($"Generated {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
            });
        });
        return pdf.GeneratePdf();
    }

    public async Task<byte[]> GenerateLowStockExcelAsync(int threshold)
    {
        var data = await _context.Inventories
            .Include(i => i.Product).Include(i => i.Warehouse)
            .Where(i => i.Quantity < threshold)
            .OrderBy(i => i.Quantity)
            .ToListAsync();

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Low Stock");
        var headers = new[] { "Product", "SKU", "Category", "Warehouse", "Quantity" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
            ws.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(DrawingColor.Tomato);
            ws.Cells[1, i + 1].Style.Font.Color.SetColor(DrawingColor.White);
        }
        int row = 2;
        foreach (var item in data)
        {
            ws.Cells[row, 1].Value = item.Product.Name;
            ws.Cells[row, 2].Value = item.Product.SKU;
            ws.Cells[row, 3].Value = item.Product.Category;
            ws.Cells[row, 4].Value = item.Warehouse.Name;
            ws.Cells[row, 5].Value = item.Quantity;
            row++;
        }
        ws.Cells[ws.Dimension.Address].AutoFitColumns();
        return package.GetAsByteArray();
    }
}
