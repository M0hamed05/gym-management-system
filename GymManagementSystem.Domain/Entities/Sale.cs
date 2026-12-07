namespace GymManagementSystem.Domain.Entities;

public class Sale
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    public decimal SubTotal { get; set; }

    public decimal Discount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public string PaymentMethod { get; set; } = "Cash";

    public Guid? MemberId { get; set; }
    public Member? Member { get; set; }

    public ICollection<SaleItem> Items { get; set; }
        = new List<SaleItem>();
}
