namespace GymManagementSystem.Application.DTOs.Trainers;

public class AddTrainerNoteDto
{
    public Guid MemberId { get; set; }
    public Guid TrainerId { get; set; }
    public string Content { get; set; } = string.Empty;
}
