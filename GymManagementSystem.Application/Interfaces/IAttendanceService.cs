using GymManagementSystem.Application.DTOs.Attendance;

namespace GymManagementSystem.Application.Interfaces;

public interface IAttendanceService
{
    Task<AttendanceDto> CheckInAsync(string searchTerm);
    Task<AttendanceDto> CheckOutAsync(Guid memberId);
    Task<List<AttendanceDto>> GetTodayAsync();
    Task<int> GetCurrentOccupancyAsync();
    Task<List<AttendanceDto>> GetByFilterAsync(DateOnly? date, string mode);
    Task<int> CloseStaleOpenSessionsAsync();
}
