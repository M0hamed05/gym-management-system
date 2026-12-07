using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class SaleReturnItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SaleReturnId { get; set; }

    public SaleReturn SaleReturn { get; set; } = null!;

    public Guid SaleItemId { get; set; }

    public SaleItem SaleItem { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitRefundAmount { get; set; }

    public decimal TotalRefundAmount { get; set; }

    public ReturnItemCondition Condition { get; set; }
}
