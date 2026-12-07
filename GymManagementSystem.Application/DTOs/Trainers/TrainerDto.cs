namespace GymManagementSystem.Application.DTOs.Trainers;

public class TrainerDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int MaxMembersCapacity { get; set; }
    public int AllowedMembers { get; set; }
    public int CurrentMembers { get; set; }
    public bool IsActive { get; set; }
}
