using System.Security.Claims;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Infrastructure.Persistence;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "Member")]
public class MemberPortalController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IDeskRequestService _requests;
    private readonly IInjuryService _injuries;
    public MemberPortalController(ApplicationDbContext db, IDeskRequestService requests, IInjuryService injuries)
    {
        _db = db;
        _requests = requests;
        _injuries = injuries;
    }
    public async Task<IActionResult> Index()
    {
        var identityId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(identityId))
            return Forbid();
        var member = await _db.Members
            .FirstOrDefaultAsync(x => x.IdentityUserId == identityId && x.IsActive);
        if (member == null)
            return NotFound("Member profile was not found.");
        var assignment = await _db.TrainerAssignments
            .Include(x => x.Trainer)
            .Where(x => x.MemberId == member.Id && x.IsActive && x.Trainer.IsActive)
            .OrderByDescending(x => x.AssignedAt)
            .FirstOrDefaultAsync();
        var model = new MemberPortalViewModel
        {
            Member = member,
            CurrentTrainer = assignment?.Trainer,
            LatestSubscription = await _db.MemberSubscriptions
                .Include(x => x.MembershipPlan)
                .Where(x => x.MemberId == member.Id)
                .OrderByDescending(x => x.StartDate)
                .FirstOrDefaultAsync(),
            Attendance = await _db.AttendanceRecords
                .Where(x => x.MemberId == member.Id)
                .OrderByDescending(x => x.CheckInTime)
                .Take(15)
                .ToListAsync(),
            CurrentOccupancy = await _db.AttendanceRecords
                .Where(x => x.CheckOutTime == null && x.AttendanceDate == DateOnly.FromDateTime(DateTime.UtcNow))
                .Select(x => x.MemberId).Distinct().CountAsync(),
            TrainerNotes = await _db.TrainerNotes
                .Include(x => x.Trainer)
                .Where(x => x.MemberId == member.Id)
                .OrderByDescending(x => x.CreatedAt)
                .Take(15)
                .ToListAsync(),
            MyRequests = await _requests.GetForMemberAsync(member.Id),
            Injuries = await _injuries.GetMemberInjuriesAsync(member.Id)
        };
        return View(model);
    }
}
