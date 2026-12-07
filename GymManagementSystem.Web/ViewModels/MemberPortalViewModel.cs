using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Application.DTOs.Requests;
using GymManagementSystem.Application.DTOs.Injuries;
namespace GymManagementSystem.Web.ViewModels;
public class MemberPortalViewModel
{
    public Member Member { get; set; } = null!;
    public MemberSubscription? LatestSubscription { get; set; }
    public Trainer? CurrentTrainer { get; set; }
    public List<AttendanceRecord> Attendance { get; set; } = new();
    public List<TrainerNote> TrainerNotes { get; set; } = new();
    public int CurrentOccupancy { get; set; }
    public List<DeskRequestDto> MyRequests { get; set; } = new();
    public List<InjuryDto> Injuries { get; set; } = new();
}
