using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.DTOs.SalesReturns;

public class CreateSaleReturnItemDto
{
    public Guid SaleItemId { get; set; }
    public int Quantity { get; set; }
    public ReturnItemCondition Condition { get; set; }
}
