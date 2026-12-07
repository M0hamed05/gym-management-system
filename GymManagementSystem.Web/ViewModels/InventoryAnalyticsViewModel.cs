namespace GymManagementSystem.Web.ViewModels;
public class InventoryAnalyticsViewModel
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string Sort { get; set; } = "best";
    public decimal TotalSales { get; set; }
    public int OrdersCount { get; set; }
    public int UnitsSold { get; set; }
    public List<ProductSalesRow> Products { get; set; } = new();
    public List<MemberSalesRow> Members { get; set; } = new();
    public List<OrderSalesRow> Orders { get; set; } = new();
    public List<LowStockRow> LowStock { get; set; } = new();
}
public record ProductSalesRow(string Name, int Quantity, decimal Revenue);
public record MemberSalesRow(string Name, string Phone, int Orders, decimal Total);
public record OrderSalesRow(string Invoice, DateTime Date, string Customer, decimal Total);
public record LowStockRow(string Name, int Stock, int Minimum);
