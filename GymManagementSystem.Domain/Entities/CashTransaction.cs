namespace GymManagementSystem.Domain.Entities;
public class CashTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Type { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public string? SourceType { get; set; }
    public string? ReferenceId { get; set; }
    public Guid? CashShiftId { get; set; }
    public CashShift? CashShift { get; set; }
}
