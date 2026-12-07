using System.Security.Claims;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using GymManagementSystem.Web.Models;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace GymManagementSystem.Web.Controllers;
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Trainer"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var trainer = await _context.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.IdentityUserId == userId && x.IsActive);
            var trainerModel = new TrainerDashboardViewModel();
            if (trainer == null)
            {
                trainerModel.Message =
                    "Your account is not linked to an active trainer profile. Please contact the manager.";
                return View("TrainerDashboard", trainerModel);
            }
            var assignments = await _context.TrainerAssignments
                .AsNoTracking()
                .Include(x => x.Member)
                .Where(x =>
                    x.TrainerId == trainer.Id &&
                    x.IsActive &&
                    x.Member.IsActive)
                .OrderBy(x => x.Member.FullName)
                .ToListAsync();
            trainerModel.TrainerName = trainer.FullName;
            trainerModel.ActiveMemberCount = assignments.Count;
            trainerModel.Members = assignments.Select(x =>
                new TrainerDashboardMemberViewModel
                {
                    MemberId = x.MemberId,
                    FullName = x.Member.FullName,
                    AssignedAt = x.AssignedAt
                }).ToList();
            var memberIds = assignments.Select(x => x.MemberId).ToList();
            trainerModel.MemberInjuries = await _context.InjuryRecords
                .AsNoTracking()
                .Include(x => x.Member)
                .Where(x => memberIds.Contains(x.MemberId))
                .OrderByDescending(x => x.Status == Domain.Enums.InjuryStatus.Active)
                .ThenByDescending(x => x.InjuryDate)
                .Select(x => new GymManagementSystem.Web.ViewModels.TrainerDashboardInjuryRow
                {
                    MemberName = x.Member.FullName,
                    Description = x.Description,
                    Severity = x.Severity,
                    Status = x.Status,
                    InjuryDate = x.InjuryDate,
                    TreatmentNotes = x.TreatmentNotes
                })
                .ToListAsync();
            return View("TrainerDashboard", trainerModel);
        }
        if (!User.IsInRole("GymManager") && !User.IsInRole("Receptionist"))
            return View();
        var now = DateTime.Now;
        var today = now.Date;
        var tomorrow = today.AddDays(1);
        var expiryLimit = today.AddDays(4);
        var todayDate = DateOnly.FromDateTime(today);
        var activeMembers = await _context.Members
            .AsNoTracking()
            .CountAsync(x => x.IsActive);
        var activeSubscriptions = await _context.MemberSubscriptions
            .AsNoTracking()
            .CountAsync(x =>
                x.Status == SubscriptionStatus.Active &&
                (!x.EndDate.HasValue || x.EndDate.Value >= today) &&
                (!x.RemainingSessions.HasValue || x.RemainingSessions.Value > 0));
        var expiringSubscriptions = await _context.MemberSubscriptions
            .AsNoTracking()
            .CountAsync(x =>
                x.Status == SubscriptionStatus.Active &&
                x.EndDate.HasValue &&
                x.EndDate.Value >= today &&
                x.EndDate.Value < expiryLimit &&
                (!x.RemainingSessions.HasValue || x.RemainingSessions.Value > 0));
        var todayAttendance = await _context.AttendanceRecords
            .AsNoTracking()
            .CountAsync(x => x.AttendanceDate == todayDate);
        var currentlyInside = await _context.AttendanceRecords
            .AsNoTracking()
            .CountAsync(x =>
                x.AttendanceDate == todayDate &&
                x.CheckOutTime == null);
        var todaySales = await _context.Sales
            .AsNoTracking()
            .Where(x => x.SaleDate >= today && x.SaleDate < tomorrow)
            .SumAsync(x => (decimal?)x.PaidAmount) ?? 0m;
        var todayExpenses = await _context.CashTransactions
            .AsNoTracking()
            .Where(x => x.Type == "Expense" &&
                        x.TransactionDate >= today &&
                        x.TransactionDate < tomorrow)
            .SumAsync(x => (decimal?)x.Amount) ?? 0m;
        var lowStockProducts = await _context.Products
            .AsNoTracking()
            .CountAsync(x =>
                x.IsActive &&
                x.CurrentStock <= x.MinimumStock);
        var activeTrainers = await _context.Trainers
            .AsNoTracking()
            .CountAsync(x => x.IsActive);
        var activeEmployeesByJobTitle = await _context.Employees
            .AsNoTracking()
            .Where(x => x.IsActive)
            .GroupBy(x => x.JobTitle)
            .Select(group => new EmployeeJobTitleCountViewModel
            {
                JobTitle = group.Key,
                Count = group.Count()
            })
            .OrderBy(x => x.JobTitle)
            .ToListAsync();
        var model = new DashboardViewModel
        {
            ActiveMembers = activeMembers,
            ActiveSubscriptions = activeSubscriptions,
            ExpiringSubscriptions = expiringSubscriptions,
            TodayAttendance = todayAttendance,
            CurrentlyInside = currentlyInside,
            TodaySales = todaySales,
            TodayExpenses = todayExpenses,
            LowStockProducts = lowStockProducts,
            ActiveTrainers = activeTrainers,
            ActiveEmployeesByJobTitle = activeEmployeesByJobTitle,
            LastUpdated = now
        };
        return View("Dashboard", model);
    }
    public IActionResult Privacy()
    {
        return View();
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}



