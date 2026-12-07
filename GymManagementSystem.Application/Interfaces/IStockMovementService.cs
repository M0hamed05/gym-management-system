using GymManagementSystem.Application.DTOs.StockMovements;

namespace GymManagementSystem.Application.Interfaces;

public interface IStockMovementService
{
    Task<IReadOnlyList<StockMovementDto>> GetAllAsync();
    Task<IReadOnlyList<StockMovementDto>> GetByProductIdAsync(Guid productId);
    Task<IReadOnlyList<InventoryStockDto>> GetInventoryAsync();
    Task<IReadOnlyList<InventoryStockDto>> GetLowStockAsync();
}
