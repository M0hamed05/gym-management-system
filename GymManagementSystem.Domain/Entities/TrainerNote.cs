namespace GymManagementSystem.Domain.Entities;

public class TrainerNote
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MemberId { get; set; }

    public Member Member { get; set; } = null!;

    public Guid TrainerId { get; set; }

    public Trainer Trainer { get; set; } = null!;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
