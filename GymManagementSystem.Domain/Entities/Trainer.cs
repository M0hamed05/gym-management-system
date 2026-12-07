namespace GymManagementSystem.Domain.Entities;

public class Trainer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? IdentityUserId { get; set; }

    public Guid? EmployeeId { get; set; }

    public Employee? Employee { get; set; }

    public int MaxMembersCapacity { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TrainerAssignment> Assignments { get; set; }
        = new List<TrainerAssignment>();
}

