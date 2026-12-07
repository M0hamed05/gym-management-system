namespace GymManagementSystem.Domain.Entities;

public class SaleReturn
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string ReturnNumber { get; set; } = string.Empty;

    public Guid SaleId { get; set; }

    public Sale Sale { get; set; } = null!;

    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

    public decimal TotalRefundAmount { get; set; }

    public string? Reason { get; set; }

    public ICollection<SaleReturnItem> Items { get; set; }
        = new List<SaleReturnItem>();
}
