using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class MemberSubscription
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MemberId { get; set; }

    public Member Member { get; set; } = null!;

    public Guid MembershipPlanId { get; set; }

    public MembershipPlan MembershipPlan { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? TotalSessions { get; set; }

    public int? RemainingSessions { get; set; }

    public SubscriptionStatus Status { get; set; }
        = SubscriptionStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastFrozenAt { get; set; }

    public DateTime? FreezeStartDate { get; set; }

    public DateTime? FreezeEndDate { get; set; }

    public int FreezeCount { get; set; }

    public decimal ApprovedDiscountAmount { get; set; }

    public string? DiscountApprovedBy { get; set; }

    public DateTime? DiscountApprovedAt { get; set; }
}

