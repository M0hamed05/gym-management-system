namespace GymManagementSystem.Application.DTOs.Purchases;

public class CreatePurchaseInvoiceDto
{
    public Guid SupplierId { get; set; }
    public string? Notes { get; set; }
    public List<CreatePurchaseInvoiceItemDto> Items { get; set; } = new();
}
