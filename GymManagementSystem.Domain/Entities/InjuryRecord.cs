using GymManagementSystem.Domain.Enums;
namespace GymManagementSystem.Domain.Entities;
public class InjuryRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public Guid? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
    public string Description { get; set; } = string.Empty;
    public InjurySeverity Severity { get; set; }
    public InjuryStatus Status { get; set; } = InjuryStatus.Active;
    public DateTime InjuryDate { get; set; } = DateTime.UtcNow;
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RecoveryDate { get; set; }
    public string? TreatmentNotes { get; set; }
}