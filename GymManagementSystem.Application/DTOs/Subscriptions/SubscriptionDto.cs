using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.DTOs.Subscriptions;

public class SubscriptionDto
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public Guid MembershipPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? TotalSessions { get; set; }
    public int? RemainingSessions { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime? LastFrozenAt { get; set; }
    public DateTime? FreezeStartDate { get; set; }
    public DateTime? FreezeEndDate { get; set; }
    public int FreezeCount { get; set; }
    public decimal ApprovedDiscountAmount { get; set; }
    public string? DiscountApprovedBy { get; set; }
    public DateTime? DiscountApprovedAt { get; set; }
}
