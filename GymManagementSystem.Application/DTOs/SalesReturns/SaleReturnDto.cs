namespace GymManagementSystem.Application.DTOs.SalesReturns;

public class SaleReturnDto
{
    public Guid Id { get; set; }
    public string ReturnNumber { get; set; } = string.Empty;
    public Guid SaleId { get; set; }
    public DateTime ReturnDate { get; set; }
    public decimal TotalRefundAmount { get; set; }
    public string? Reason { get; set; }
    public List<SaleReturnItemDto> Items { get; set; } = new();
}
