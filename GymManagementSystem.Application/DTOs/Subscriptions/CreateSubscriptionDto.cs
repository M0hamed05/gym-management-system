namespace GymManagementSystem.Application.DTOs.Subscriptions;

public class CreateSubscriptionDto
{
    public Guid MemberId { get; set; }
    public Guid MembershipPlanId { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public decimal DiscountAmount { get; set; }
    public bool DiscountManagerApproved { get; set; }
    public string? DiscountApprovedBy { get; set; }
}
