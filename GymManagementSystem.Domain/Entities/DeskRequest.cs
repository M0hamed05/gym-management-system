using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class DeskRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DeskRequestType Type { get; set; }

    public DeskRequestStatus Status { get; set; } = DeskRequestStatus.Pending;

    public Guid MemberId { get; set; }

    public Member Member { get; set; } = null!;

    public Guid SubscriptionId { get; set; }

    public MemberSubscription Subscription { get; set; } = null!;

    public int? FreezeDays { get; set; }

    public decimal? DiscountAmount { get; set; }

    public string? Reason { get; set; }

    public string RequestedByName { get; set; } = string.Empty;

    public string RequestedByRole { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? ResolvedByName { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public string? ResolutionNote { get; set; }
}
