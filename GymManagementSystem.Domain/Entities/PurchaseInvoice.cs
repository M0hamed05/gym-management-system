namespace GymManagementSystem.Domain.Entities;

public class PurchaseInvoice
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string InvoiceNumber { get; set; } = string.Empty;

    public Guid SupplierId { get; set; }

    public Supplier Supplier { get; set; } = null!;

    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

    public decimal TotalAmount { get; set; }

    public string? Notes { get; set; }

    public ICollection<PurchaseInvoiceItem> Items { get; set; }
        = new List<PurchaseInvoiceItem>();
}
