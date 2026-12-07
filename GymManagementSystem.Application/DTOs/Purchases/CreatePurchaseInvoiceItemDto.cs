namespace GymManagementSystem.Application.DTOs.Purchases;

public class CreatePurchaseInvoiceItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
}
