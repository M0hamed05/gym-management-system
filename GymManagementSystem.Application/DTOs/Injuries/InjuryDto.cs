using GymManagementSystem.Domain.Enums;
namespace GymManagementSystem.Application.DTOs.Injuries;
public class InjuryDto
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public Guid? TrainerId { get; set; }
    public string? TrainerName { get; set; }
    public string Description { get; set; } = string.Empty;
    public InjurySeverity Severity { get; set; }
    public InjuryStatus Status { get; set; }
    public DateTime InjuryDate { get; set; }
    public DateTime RecordedAt { get; set; }
    public DateTime? RecoveryDate { get; set; }
    public string? TreatmentNotes { get; set; }
}