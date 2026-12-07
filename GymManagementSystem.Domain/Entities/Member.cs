using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Domain.Entities;

public class Member
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }
    public string? IdentityUserId { get; set; }

    public DateTime? BirthDate { get; set; }

    public Gender? Gender { get; set; }

    public string? Address { get; set; }

    public string Barcode { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MemberSubscription> Subscriptions { get; set; }
        = new List<MemberSubscription>();
}

