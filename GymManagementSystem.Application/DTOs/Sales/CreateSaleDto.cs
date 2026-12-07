namespace GymManagementSystem.Application.DTOs.Sales;

public class CreateSaleDto
{
    public decimal Discount { get; set; }
    public decimal PaidAmount { get; set; }
    public Guid? MemberId { get; set; }
    public List<CreateSaleItemDto> Items { get; set; } = new();
}
