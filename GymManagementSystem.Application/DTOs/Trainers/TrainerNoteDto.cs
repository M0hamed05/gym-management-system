namespace GymManagementSystem.Application.DTOs.Trainers;

public class TrainerNoteDto
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public Guid TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
