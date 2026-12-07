namespace GymManagementSystem.Application.DTOs.MembershipPlans;

using GymManagementSystem.Domain.Enums;

public class MembershipPlanDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MembershipType Type { get; set; }
    public decimal Price { get; set; }
    public int? DurationInDays { get; set; }
    public int? TotalSessions { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
