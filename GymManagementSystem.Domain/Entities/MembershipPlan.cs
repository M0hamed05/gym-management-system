using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class MembershipPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public MembershipType Type { get; set; }

    public decimal Price { get; set; }

    public int? DurationInDays { get; set; }

    public int? TotalSessions { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MemberSubscription> Subscriptions { get; set; }
        = new List<MemberSubscription>();
}
