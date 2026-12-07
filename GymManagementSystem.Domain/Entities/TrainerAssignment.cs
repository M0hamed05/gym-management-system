namespace GymManagementSystem.Domain.Entities;

public class TrainerAssignment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MemberId { get; set; }

    public Member Member { get; set; } = null!;

    public Guid TrainerId { get; set; }

    public Trainer Trainer { get; set; } = null!;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public DateTime? EndedAt { get; set; }

    public bool IsActive { get; set; } = true;
}
