using GymManagementSystem.Application.DTOs.Sales;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class SaleService : ISaleService
{
    private readonly ApplicationDbContext _context;

    public SaleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SaleDto>> GetAllAsync()
    {
        var sales = await _context.Sales
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.SaleDate)
            .ToListAsync();

        return sales.Select(MapToDto).ToList();
    }

    public async Task<SaleDto?> GetByIdAsync(Guid id)
    {
        var sale = await _context.Sales
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        return sale == null ? null : MapToDto(sale);
    }

    public async Task<SaleDto> CreateAsync(CreateSaleDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            throw new ArgumentException("A sale must contain at least one item.");

        if (dto.Discount < 0 || dto.PaidAmount < 0)
            throw new ArgumentException("Discount and paid amount cannot be negative.");

        if (dto.Items.Any(x => x.ProductId == Guid.Empty || x.Quantity <= 0))
            throw new ArgumentException("Every item must have a valid product and quantity.");

        if (dto.Items.GroupBy(x => x.ProductId).Any(g => g.Count() > 1))
            throw new ArgumentException("Each product must appear only once in the invoice.");

        if (dto.MemberId.HasValue && !await _context.Members.AnyAsync(x => x.Id == dto.MemberId.Value && x.IsActive))
            throw new InvalidOperationException("Selected member does not exist or is inactive.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var productIds = dto.Items.Select(x => x.ProductId).ToList();

        var products = await _context.Products
            .Where(x => productIds.Contains(x.Id) && x.IsActive)
            .ToListAsync();

        if (products.Count != productIds.Count)
            throw new InvalidOperationException("One or more products do not exist or are inactive.");

        foreach (var item in dto.Items)
        {
            var product = products.First(x => x.Id == item.ProductId);

            if (product.CurrentStock < item.Quantity)
                throw new InvalidOperationException(
                    $"Insufficient stock for product: {product.Name}.");
        }

        var subTotal = dto.Items.Sum(item =>
        {
            var product = products.First(x => x.Id == item.ProductId);
            return product.SellingPrice * item.Quantity;
        });

        if (dto.Discount > subTotal)
            throw new ArgumentException("Discount cannot exceed the subtotal.");

        var totalAmount = subTotal - dto.Discount;

        if (dto.PaidAmount != totalAmount)
            throw new ArgumentException("Paid amount must equal the total amount. Cash only.");

        var sale = new Sale
        {
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            SaleDate = DateTime.UtcNow,
            SubTotal = subTotal,
            Discount = dto.Discount,
            TotalAmount = totalAmount,
            PaidAmount = dto.PaidAmount,
            PaymentMethod = "Cash",
            MemberId = dto.MemberId
        };

        foreach (var item in dto.Items)
        {
            var product = products.First(x => x.Id == item.ProductId);
            var lineTotal = product.SellingPrice * item.Quantity;

            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.SellingPrice,
                TotalPrice = lineTotal
            });

            product.CurrentStock -= item.Quantity;

            _context.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = "SaleOut",
                Quantity = item.Quantity,
                MovementDate = DateTime.UtcNow,
                ReferenceNumber = sale.InvoiceNumber,
                Notes = "Stock deducted from sale."
            });
        }

        _context.Sales.Add(sale);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        var savedSale = await _context.Sales
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstAsync(x => x.Id == sale.Id);

        return MapToDto(savedSale);
    }

    private static SaleDto MapToDto(Sale sale)
    {
        return new SaleDto
        {
            Id = sale.Id,
            InvoiceNumber = sale.InvoiceNumber,
            SaleDate = sale.SaleDate,
            SubTotal = sale.SubTotal,
            Discount = sale.Discount,
            TotalAmount = sale.TotalAmount,
            PaidAmount = sale.PaidAmount,
            PaymentMethod = sale.PaymentMethod,
            Items = sale.Items.Select(item => new SaleItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            }).ToList()
        };
    }
}
