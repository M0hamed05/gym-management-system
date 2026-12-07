namespace GymManagementSystem.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public string MovementType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public DateTime MovementDate { get; set; } = DateTime.UtcNow;

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }
}
