using GymManagementSystem.Application.DTOs.Attendance;
namespace GymManagementSystem.Web.ViewModels;
public class AttendanceIndexViewModel
{
    public List<AttendanceDto> Records { get; set; } = new();
    public int CurrentOccupancy { get; set; }
    public DateTime? FilterDate { get; set; }
    public string FilterMode { get; set; } = "inside"; // inside, all, completed
    public string? DateFilterInput { get; set; }
}
