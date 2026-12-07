using System.Security.Claims;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Web.Controllers;

[Authorize]
public class DeskRequestsController : Controller
{
    private readonly IDeskRequestService _requests;
    private readonly ApplicationDbContext _db;

    public DeskRequestsController(IDeskRequestService requests, ApplicationDbContext db)
    {
        _requests = requests;
        _db = db;
    }

    [Authorize(Roles = "GymManager,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Index(string? status)
    {
        DeskRequestStatus? filter = null;
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<DeskRequestStatus>(status, true, out var parsed))
            filter = parsed;
        ViewBag.Status = status ?? "";
        var items = await _requests.GetAllAsync(filter);
        return View(items);
    }

    [Authorize(Roles = "Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDiscountRequest(Guid memberId, Guid subscriptionId, decimal discountAmount, string? reason)
    {
        try
        {
            await _requests.CreateDiscountRequestAsync(memberId, subscriptionId, discountAmount, reason,
                User.Identity?.Name ?? "Receptionist", "Receptionist");
            TempData["Success"] = "Discount request sent to admin for approval.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return Redirect(Request.Headers.Referer.ToString() is string r && !string.IsNullOrWhiteSpace(r) ? r : Url.Action("Index", "Subscriptions")!);
    }

    [Authorize(Roles = "Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFreezeRequest(Guid memberId, Guid subscriptionId, int freezeDays, string? reason)
    {
        try
        {
            await _requests.CreateFreezeRequestAsync(memberId, subscriptionId, freezeDays, reason,
                User.Identity?.Name ?? "Receptionist", "Receptionist");
            TempData["Success"] = "Freeze request sent to admin for approval.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return Redirect(Request.Headers.Referer.ToString() is string r && !string.IsNullOrWhiteSpace(r) ? r : Url.Action("Index", "Subscriptions")!);
    }

    [Authorize(Roles = "Member")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MemberFreezeRequest(Guid subscriptionId, int freezeDays, string? reason)
    {
        try
        {
            var identityId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = await _db.Members.FirstOrDefaultAsync(x => x.IdentityUserId == identityId && x.IsActive);
            if (member == null) return Forbid();
            await _requests.CreateFreezeRequestAsync(member.Id, subscriptionId, freezeDays, reason,
                member.FullName, "Member");
            TempData["Success"] = "Your freeze request was sent to reception/admin. You'll see the status here once reviewed.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Index", "MemberPortal");
    }

    [Authorize(Roles = "GymManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(Guid id, string? note)
    {
        try
        {
            await _requests.ApproveAsync(id, User.Identity?.Name ?? "GymManager", note);
            TempData["Success"] = "Request approved.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "GymManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(Guid id, string? note)
    {
        try
        {
            await _requests.RejectAsync(id, User.Identity?.Name ?? "GymManager", note);
            TempData["Success"] = "Request rejected.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
