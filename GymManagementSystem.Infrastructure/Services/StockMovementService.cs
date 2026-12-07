using GymManagementSystem.Application.DTOs.StockMovements;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class StockMovementService : IStockMovementService
{
    private readonly ApplicationDbContext _context;

    public StockMovementService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StockMovementDto>> GetAllAsync()
    {
        return await _context.StockMovements
            .AsNoTracking()
            .Include(x => x.Product)
            .OrderByDescending(x => x.MovementDate)
            .Select(x => new StockMovementDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                MovementType = x.MovementType,
                Quantity = x.Quantity,
                MovementDate = x.MovementDate,
                ReferenceNumber = x.ReferenceNumber,
                Notes = x.Notes
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<StockMovementDto>> GetByProductIdAsync(Guid productId)
    {
        return await _context.StockMovements
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .Include(x => x.Product)
            .OrderByDescending(x => x.MovementDate)
            .Select(x => new StockMovementDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                MovementType = x.MovementType,
                Quantity = x.Quantity,
                MovementDate = x.MovementDate,
                ReferenceNumber = x.ReferenceNumber,
                Notes = x.Notes
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryStockDto>> GetInventoryAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new InventoryStockDto
            {
                ProductId = x.Id,
                ProductName = x.Name,
                Barcode = x.Barcode,
                CurrentStock = x.CurrentStock,
                MinimumStock = x.MinimumStock,
                IsLowStock = x.CurrentStock <= x.MinimumStock
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryStockDto>> GetLowStockAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Where(x => x.IsActive && x.CurrentStock <= x.MinimumStock)
            .OrderBy(x => x.CurrentStock)
            .Select(x => new InventoryStockDto
            {
                ProductId = x.Id,
                ProductName = x.Name,
                Barcode = x.Barcode,
                CurrentStock = x.CurrentStock,
                MinimumStock = x.MinimumStock,
                IsLowStock = true
            })
            .ToListAsync();
    }
}
