using GymManagementSystem.Application.DTOs.Subscriptions;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager,Receptionist")]
public class SubscriptionsController : Controller
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IMemberService _memberService;
    private readonly IMembershipPlanService _planService;
    private readonly IDeskRequestService _deskRequests;
    public SubscriptionsController(
        ISubscriptionService subscriptionService,
        IMemberService memberService,
        IMembershipPlanService planService,
        IDeskRequestService deskRequests)
    {
        _subscriptionService = subscriptionService;
        _memberService = memberService;
        _planService = planService;
        _deskRequests = deskRequests;
    }
    public async Task<IActionResult> Index()
    {
        var model = new SubscriptionIndexViewModel
        {
            Subscriptions = await _subscriptionService.GetAllAsync(),
            PendingRequests = (await _deskRequests.GetAllAsync()).Where(x => x.Status == DeskRequestStatus.Pending).ToList()
        };
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new SubscriptionCreateViewModel();
        await PopulateCreateListsAsync(model);
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubscriptionCreateViewModel model)
    {
        bool isManager = User.IsInRole("GymManager");
        if (!isManager && model.DiscountAmount > 0)
            ModelState.AddModelError(nameof(model.DiscountAmount), "Only a gym manager can approve a discount. Use 'Ask Admin for Discount' from the subscriptions list.");
        if (!ModelState.IsValid)
        {
            await PopulateCreateListsAsync(model);
            return View(model);
        }
        try
        {
            var dto = new CreateSubscriptionDto
            {
                MemberId = model.MemberId,
                MembershipPlanId = model.MembershipPlanId,
                StartDate = model.StartDate,
                DiscountAmount = model.DiscountAmount,
                DiscountManagerApproved = isManager && model.DiscountAmount > 0,
                DiscountApprovedBy = isManager && model.DiscountAmount > 0 ? User.Identity?.Name : null
            };
            await _subscriptionService.CreateAsync(dto);
            TempData["Success"] = "Subscription created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateCreateListsAsync(model);
            return View(model);
        }
    }
    [HttpGet]
    public async Task<IActionResult> Renew(Guid id)
    {
        var subscription = await _subscriptionService.GetByIdAsync(id);
        if (subscription == null) return NotFound();
        return View(new SubscriptionRenewViewModel
        {
            SubscriptionId = subscription.Id,
            MemberName = subscription.MemberName,
            PlanName = subscription.PlanName,
            StartDate = DateTime.Today
        });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Renew(SubscriptionRenewViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _subscriptionService.RenewAsync(model.SubscriptionId, model.StartDate);
            TempData["Success"] = "Subscription renewed successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
    [HttpPost]
    [Authorize(Roles = "GymManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Freeze(Guid id, int days)
    {
        try
        {
            var approvedBy = User.Identity?.Name ?? "GymManager";
            await _subscriptionService.FreezeAsync(id, days, approvedBy, managerApproved: true);
            TempData["Success"] = "Subscription frozen successfully.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [Authorize(Roles = "GymManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unfreeze(Guid id)
    {
        try
        {
            await _subscriptionService.UnfreezeAsync(id);
            TempData["Success"] = "Subscription unfrozen successfully.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [Authorize(Roles = "GymManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var result = await _subscriptionService.CancelAsync(id);
        TempData[result ? "Success" : "Error"] = result ? "Subscription cancelled successfully." : "Subscription was not found.";
        return RedirectToAction(nameof(Index));
    }
    private async Task PopulateCreateListsAsync(SubscriptionCreateViewModel model)
    {
        var members = await _memberService.GetAllAsync();
        var plans = await _planService.GetAllAsync();
        model.Members = members.Where(x => x.IsActive).OrderBy(x => x.FullName)
            .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = $"{x.FullName} - {x.Phone}" }).ToList();
        model.Plans = plans.Where(x => x.IsActive).OrderBy(x => x.Name)
            .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = $"{x.Name} - {x.Price:N2}" }).ToList();
    }
}
