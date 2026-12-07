using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager,Receptionist")]
public class AttendanceController : Controller
{
    private readonly IAttendanceService _attendanceService;
    public AttendanceController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? date, string mode = "inside")
    {
        DateOnly? filterDate = date.HasValue ? DateOnly.FromDateTime(date.Value.Date) : null;
        mode = (mode ?? "inside").ToLowerInvariant();
        if (mode != "inside" && mode != "all" && mode != "completed") mode = "inside";

        var model = new AttendanceIndexViewModel
        {
            Records = await _attendanceService.GetByFilterAsync(filterDate, mode),
            CurrentOccupancy = await _attendanceService.GetCurrentOccupancyAsync(),
            FilterDate = date,
            FilterMode = mode,
            DateFilterInput = date?.ToString("yyyy-MM-dd")
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(string searchTerm)
    {
        try
        {
            var attendance = await _attendanceService.CheckInAsync(searchTerm);
            TempData["Success"] = $"Check-in recorded for {attendance.MemberName}.";
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is KeyNotFoundException ||
            ex is InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(Guid memberId, DateTime? date, string? mode)
    {
        try
        {
            var attendance = await _attendanceService.CheckOutAsync(memberId);
            TempData["Success"] = $"Check-out recorded for {attendance.MemberName}.";
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is KeyNotFoundException ||
            ex is InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { date = date?.ToString("yyyy-MM-dd"), mode });
    }
}
