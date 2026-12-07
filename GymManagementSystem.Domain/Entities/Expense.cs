namespace GymManagementSystem.Domain.Entities;
public class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public string? PaidTo { get; set; }
    public string? Notes { get; set; }
}
