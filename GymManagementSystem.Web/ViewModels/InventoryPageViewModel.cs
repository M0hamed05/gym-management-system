using GymManagementSystem.Application.DTOs.StockMovements;
namespace GymManagementSystem.Web.ViewModels;
public class InventoryPageViewModel
{
    public IReadOnlyList<InventoryStockDto> Inventory { get; set; } = [];
    public IReadOnlyList<InventoryStockDto> LowStock { get; set; } = [];
    public IReadOnlyList<StockMovementDto> Movements { get; set; } = [];
}
