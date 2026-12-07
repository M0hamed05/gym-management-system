namespace GymManagementSystem.Application.DTOs.Trainers;

public class CreateTrainerDto
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int MaxMembersCapacity { get; set; }
    public decimal BaseSalary { get; set; }
}
