using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.DTOs.Requests;

public class DeskRequestDto
{
    public Guid Id { get; set; }
    public DeskRequestType Type { get; set; }
    public DeskRequestStatus Status { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public Guid SubscriptionId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public int? FreezeDays { get; set; }
    public decimal? DiscountAmount { get; set; }
    public string? Reason { get; set; }
    public string RequestedByName { get; set; } = string.Empty;
    public string RequestedByRole { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? ResolvedByName { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolutionNote { get; set; }
}
