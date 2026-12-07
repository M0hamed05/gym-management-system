using GymManagementSystem.Application.DTOs.MembershipPlans;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager,Receptionist")]
public class MembershipPlansController : Controller
{
    private readonly IMembershipPlanService _planService;
    public MembershipPlansController(IMembershipPlanService planService)
    {
        _planService = planService;
    }
    public async Task<IActionResult> Index()
    {
        var plans = await _planService.GetAllAsync();
        return View(plans);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateMembershipPlanDto());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMembershipPlanDto model)
    {
        if (!ModelState.IsValid)
            return View(model);
        try
        {
            await _planService.CreateAsync(model);
            TempData["Success"] = "Membership plan created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var plan = await _planService.GetByIdAsync(id);
        if (plan == null)
            return NotFound();
        var model = new UpdateMembershipPlanDto
        {
            Name = plan.Name,
            Description = plan.Description,
            Type = plan.Type,
            Price = plan.Price,
            DurationInDays = plan.DurationInDays,
            TotalSessions = plan.TotalSessions
        };
        ViewBag.PlanId = id;
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateMembershipPlanDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.PlanId = id;
            return View(model);
        }
        try
        {
            await _planService.UpdateAsync(id, model);
            TempData["Success"] = "Membership plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.PlanId = id;
            return View(model);
        }
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var result = await _planService.DeactivateAsync(id);
        if (!result)
            return NotFound();
        TempData["Success"] = "Membership plan deactivated successfully.";
        return RedirectToAction(nameof(Index));
    }
}

