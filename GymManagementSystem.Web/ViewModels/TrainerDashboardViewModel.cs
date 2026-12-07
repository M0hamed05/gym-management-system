using GymManagementSystem.Domain.Entities;
namespace GymManagementSystem.Web.ViewModels;
public class TrainerDashboardViewModel
{
    public string TrainerName { get; set; } = string.Empty;
    public int ActiveMemberCount { get; set; }
    public string? Message { get; set; }
    public List<TrainerDashboardMemberViewModel> Members { get; set; } = new();
    public List<TrainerDashboardInjuryRow> MemberInjuries { get; set; } = new();
}
public class TrainerDashboardMemberViewModel
{
    public Guid MemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
}
public class TrainerDashboardInjuryRow
{
    public string MemberName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GymManagementSystem.Domain.Enums.InjurySeverity Severity { get; set; }
    public GymManagementSystem.Domain.Enums.InjuryStatus Status { get; set; }
    public DateTime InjuryDate { get; set; }
    public string? TreatmentNotes { get; set; }
}
