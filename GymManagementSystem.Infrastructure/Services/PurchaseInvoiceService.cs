using GymManagementSystem.Application.DTOs.Purchases;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class PurchaseInvoiceService : IPurchaseInvoiceService
{
    private readonly ApplicationDbContext _context;

    public PurchaseInvoiceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PurchaseInvoiceDto>> GetAllAsync()
    {
        var invoices = await _context.PurchaseInvoices
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.InvoiceDate)
            .ToListAsync();

        return invoices.Select(MapToDto).ToList();
    }

    public async Task<PurchaseInvoiceDto?> GetByIdAsync(Guid id)
    {
        var invoice = await _context.PurchaseInvoices
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        return invoice == null ? null : MapToDto(invoice);
    }

    public async Task<PurchaseInvoiceDto> CreateAsync(CreatePurchaseInvoiceDto dto)
    {
        if (dto.SupplierId == Guid.Empty)
            throw new ArgumentException("A supplier is required.");

        if (dto.Items == null || dto.Items.Count == 0)
            throw new ArgumentException("A purchase invoice must contain at least one item.");

        if (dto.Items.Any(x => x.ProductId == Guid.Empty ||
                               x.Quantity <= 0 ||
                               x.UnitCost < 0))
            throw new ArgumentException("Invalid purchase item data.");

        if (dto.Items.GroupBy(x => x.ProductId).Any(g => g.Count() > 1))
            throw new ArgumentException("Each product must appear only once in the invoice.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(x => x.Id == dto.SupplierId && x.IsActive);

        if (supplier == null)
            throw new InvalidOperationException("Supplier does not exist or is inactive.");

        var productIds = dto.Items.Select(x => x.ProductId).ToList();

        var products = await _context.Products
            .Where(x => productIds.Contains(x.Id) && x.IsActive)
            .ToListAsync();

        if (products.Count != productIds.Count)
            throw new InvalidOperationException("One or more products do not exist or are inactive.");

        var invoice = new PurchaseInvoice
        {
            InvoiceNumber = $"PUR-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            SupplierId = supplier.Id,
            InvoiceDate = DateTime.UtcNow,
            Notes = dto.Notes?.Trim(),
            TotalAmount = 0
        };

        foreach (var item in dto.Items)
        {
            var product = products.First(x => x.Id == item.ProductId);
            var lineTotal = item.Quantity * item.UnitCost;

            invoice.Items.Add(new PurchaseInvoiceItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitCost = item.UnitCost,
                TotalCost = lineTotal
            });

            invoice.TotalAmount += lineTotal;

            product.CurrentStock += item.Quantity;
            product.PurchasePrice = item.UnitCost;

            _context.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = "PurchaseIn",
                Quantity = item.Quantity,
                MovementDate = DateTime.UtcNow,
                ReferenceNumber = invoice.InvoiceNumber,
                Notes = "Stock added from purchase invoice."
            });
        }

        _context.PurchaseInvoices.Add(invoice);
        var cashShift = await _context.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed);
        if (invoice.TotalAmount > 0)
        {
            _context.CashTransactions.Add(new CashTransaction
            {
                Type = "Expense",
                Category = "InventoryPurchase",
                Description = $"Inventory purchase - {invoice.InvoiceNumber}",
                Amount = invoice.TotalAmount,
                TransactionDate = invoice.InvoiceDate,
                SourceType = "PurchaseInvoice",
                ReferenceId = invoice.Id.ToString(),
                CashShiftId = cashShift?.Id
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        var savedInvoice = await _context.PurchaseInvoices
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstAsync(x => x.Id == invoice.Id);

        return MapToDto(savedInvoice);
    }

    private static PurchaseInvoiceDto MapToDto(PurchaseInvoice invoice)
    {
        return new PurchaseInvoiceDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            SupplierId = invoice.SupplierId,
            SupplierName = invoice.Supplier.Name,
            InvoiceDate = invoice.InvoiceDate,
            TotalAmount = invoice.TotalAmount,
            Notes = invoice.Notes,
            Items = invoice.Items.Select(item => new PurchaseInvoiceItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitCost = item.UnitCost,
                TotalCost = item.TotalCost
            }).ToList()
        };
    }
}
