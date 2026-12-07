using GymManagementSystem.Domain.Enums;
namespace GymManagementSystem.Application.DTOs.Injuries;
public class CreateInjuryDto
{
    public Guid MemberId { get; set; }
    public Guid? TrainerId { get; set; }
    public string Description { get; set; } = string.Empty;
    public InjurySeverity Severity { get; set; }
    public DateTime? InjuryDate { get; set; }
    public string? TreatmentNotes { get; set; }
}