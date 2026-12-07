namespace GymManagementSystem.Application.DTOs.StockMovements;

public class InventoryStockDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public bool IsLowStock { get; set; }
}
