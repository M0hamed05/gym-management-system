namespace GymManagementSystem.Application.DTOs.SalesReturns;

public class SaleReturnItemDto
{
    public Guid SaleItemId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitRefundAmount { get; set; }
    public decimal TotalRefundAmount { get; set; }
    public string Condition { get; set; } = string.Empty;
}
