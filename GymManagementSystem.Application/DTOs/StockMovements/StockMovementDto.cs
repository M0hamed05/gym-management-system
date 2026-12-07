namespace GymManagementSystem.Application.DTOs.StockMovements;

public class StockMovementDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime MovementDate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}
