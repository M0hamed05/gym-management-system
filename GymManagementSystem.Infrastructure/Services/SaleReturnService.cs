using GymManagementSystem.Application.DTOs.SalesReturns;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class SaleReturnService : ISaleReturnService
{
    private readonly ApplicationDbContext _context;

    public SaleReturnService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SaleReturnDto>> GetAllAsync()
    {
        var returns = await _context.SaleReturns
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.SaleItem)
                    .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.ReturnDate)
            .ToListAsync();

        return returns.Select(MapToDto).ToList();
    }

    public async Task<SaleReturnDto?> GetByIdAsync(Guid id)
    {
        var saleReturn = await _context.SaleReturns
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.SaleItem)
                    .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        return saleReturn == null ? null : MapToDto(saleReturn);
    }

    public async Task<SaleReturnDto> CreateAsync(CreateSaleReturnDto dto)
    {
        if (dto.SaleId == Guid.Empty)
            throw new ArgumentException("A sale is required.");

        if (dto.Items == null || dto.Items.Count == 0)
            throw new ArgumentException("A return must contain at least one item.");

        if (dto.Items.Any(x => x.SaleItemId == Guid.Empty || x.Quantity <= 0))
            throw new ArgumentException("Invalid return item data.");

        if (dto.Items.GroupBy(x => x.SaleItemId).Any(g => g.Count() > 1))
            throw new ArgumentException("Each sale item must appear only once.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var sale = await _context.Sales
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == dto.SaleId);

        if (sale == null)
            throw new InvalidOperationException("Sale does not exist.");

        var saleItemIds = dto.Items.Select(x => x.SaleItemId).ToList();

        var saleItems = await _context.SaleItems
            .Include(x => x.Product)
            .Where(x => saleItemIds.Contains(x.Id) && x.SaleId == sale.Id)
            .ToListAsync();

        if (saleItems.Count != saleItemIds.Count)
            throw new InvalidOperationException("One or more items do not belong to this sale.");

        var previousReturns = await _context.SaleReturnItems
            .Where(x => saleItemIds.Contains(x.SaleItemId))
            .ToListAsync();

        var saleReturn = new SaleReturn
        {
            ReturnNumber = $"RET-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            SaleId = sale.Id,
            ReturnDate = DateTime.UtcNow,
            Reason = dto.Reason?.Trim()
        };

        foreach (var requestedItem in dto.Items)
        {
            var saleItem = saleItems.First(x => x.Id == requestedItem.SaleItemId);

            var alreadyReturned = previousReturns
                .Where(x => x.SaleItemId == saleItem.Id)
                .Sum(x => x.Quantity);

            var availableQuantity = saleItem.Quantity - alreadyReturned;

            if (requestedItem.Quantity > availableQuantity)
                throw new InvalidOperationException(
                    $"Return quantity exceeds the remaining quantity for {saleItem.Product.Name}.");

            if (requestedItem.Condition != ReturnItemCondition.UnopenedUnused)
            {
                throw new InvalidOperationException(
                    "Only unopened and unused products can be returned.");
            }

            var returnCondition = requestedItem.Condition;

            var unitRefundAmount = saleItem.UnitPrice;

            var lineTotal = unitRefundAmount * requestedItem.Quantity;

            saleReturn.Items.Add(new SaleReturnItem
            {
                SaleItemId = saleItem.Id,
                Quantity = requestedItem.Quantity,
                UnitRefundAmount = unitRefundAmount,
                TotalRefundAmount = lineTotal,
                Condition = returnCondition
            });

            saleReturn.TotalRefundAmount += lineTotal;

            saleItem.Product.CurrentStock += requestedItem.Quantity;

            _context.StockMovements.Add(new StockMovement
            {
                ProductId = saleItem.ProductId,
                MovementType = "ReturnIn",
                Quantity = requestedItem.Quantity,
                MovementDate = DateTime.UtcNow,
                ReferenceNumber = saleReturn.ReturnNumber,
                Notes = "Stock returned from customer."
            });
        }

        var totalPreviousRefunds = await _context.SaleReturns
            .Where(x => x.SaleId == sale.Id)
            .SumAsync(x => (decimal?)x.TotalRefundAmount) ?? 0m;

        if (totalPreviousRefunds + saleReturn.TotalRefundAmount > sale.PaidAmount)
            throw new InvalidOperationException("Refund amount cannot exceed the paid sale amount.");

        _context.SaleReturns.Add(saleReturn);
        var cashShift = await _context.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed);
        if (saleReturn.TotalRefundAmount > 0)
        {
            _context.CashTransactions.Add(new CashTransaction
            {
                Type = "Expense",
                Category = "SalesReturn",
                Description = $"Customer refund - {saleReturn.ReturnNumber}",
                Amount = saleReturn.TotalRefundAmount,
                TransactionDate = saleReturn.ReturnDate,
                SourceType = "SaleReturn",
                ReferenceId = saleReturn.Id.ToString(),
                CashShiftId = cashShift?.Id
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        var savedReturn = await _context.SaleReturns
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.SaleItem)
                    .ThenInclude(x => x.Product)
            .FirstAsync(x => x.Id == saleReturn.Id);

        return MapToDto(savedReturn);
    }

    private static SaleReturnDto MapToDto(SaleReturn saleReturn)
    {
        return new SaleReturnDto
        {
            Id = saleReturn.Id,
            ReturnNumber = saleReturn.ReturnNumber,
            SaleId = saleReturn.SaleId,
            ReturnDate = saleReturn.ReturnDate,
            TotalRefundAmount = saleReturn.TotalRefundAmount,
            Reason = saleReturn.Reason,
            Items = saleReturn.Items.Select(item => new SaleReturnItemDto
            {
                SaleItemId = item.SaleItemId,
                ProductName = item.SaleItem.Product.Name,
                Quantity = item.Quantity,
                UnitRefundAmount = item.UnitRefundAmount,
                TotalRefundAmount = item.TotalRefundAmount,
                Condition = item.Condition.ToString()
            }).ToList()
        };
    }
}
