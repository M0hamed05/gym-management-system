namespace GymManagementSystem.Application.DTOs.SalesReturns;

public class CreateSaleReturnDto
{
    public Guid SaleId { get; set; }
    public string? Reason { get; set; }
    public List<CreateSaleReturnItemDto> Items { get; set; } = new();
}
