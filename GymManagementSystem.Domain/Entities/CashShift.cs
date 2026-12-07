namespace GymManagementSystem.Domain.Entities;
public class CashShift
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OpenedBy { get; set; } = string.Empty;
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public decimal OpeningBalance { get; set; }
    public string? ClosedBy { get; set; }
    public DateTime? ClosedAt { get; set; }
    public decimal? ExpectedClosingBalance { get; set; }
    public decimal? ActualClosingBalance { get; set; }
    public decimal? Difference { get; set; }
    public bool IsClosed { get; set; }
    public ICollection<CashTransaction> Transactions { get; set; } = new List<CashTransaction>();
}
