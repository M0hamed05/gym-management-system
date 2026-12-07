using GymManagementSystem.Application.DTOs.Trainers;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager")]
public class TrainersController : Controller
{
    private readonly ITrainerService _trainerService;
    private readonly IMemberService _memberService;
    public TrainersController(
        ITrainerService trainerService,
        IMemberService memberService)
    {
        _trainerService = trainerService;
        _memberService = memberService;
    }
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var trainers = await _trainerService.GetAllAsync();
        var model = new TrainerIndexViewModel
        {
            Trainers = trainers
        };
        return View(model);
    }
    [HttpGet]
    public IActionResult Create()
        => RedirectToAction("Create", "StaffAccounts", new { jobTitle = "Trainer" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateTrainerDto model)
        => RedirectToAction("Create", "StaffAccounts", new { jobTitle = "Trainer" });

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var trainer = await _trainerService.GetByIdAsync(id);
        if (trainer == null) return NotFound();
        return View(new UpdateTrainerDto
        {
            FullName = trainer.FullName,
            Phone = trainer.Phone,
            Email = trainer.Email,
            MaxMembersCapacity = trainer.MaxMembersCapacity
        });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateTrainerDto model)
    {
        try
        {
            await _trainerService.UpdateAsync(id, model);
            TempData["Success"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is InvalidOperationException ||
            ex is KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        try
        {
            var result = await _trainerService.DeactivateAsync(id);
            TempData[result ? "Success" : "Error"] =
                result ? "Trainer deactivated successfully." : "Trainer was not found.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Assignments(Guid id)
    {
        var trainer = await _trainerService.GetByIdAsync(id);
        if (trainer == null) return NotFound();
        var model = new TrainerAssignmentsViewModel
        {
            Trainer = trainer,
            Assignments = await _trainerService.GetAssignmentsAsync(id),
            Members = (await _memberService.GetAllAsync())
                .Where(x => x.IsActive)
                .ToList(),
            Trainers = (await _trainerService.GetAllAsync())
                .Where(x => x.IsActive && x.Id != id)
                .ToList()
        };
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(Guid trainerId, Guid memberId)
    {
        try
        {
            await _trainerService.AssignMemberAsync(trainerId, memberId);
            TempData["Success"] = "Member assigned successfully.";
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is InvalidOperationException ||
            ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Assignments), new { id = trainerId });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Transfer(
        Guid sourceTrainerId,
        Guid targetTrainerId)
    {
        try
        {
            var count = await _trainerService.TransferMembersAsync(
                sourceTrainerId, targetTrainerId);
            TempData["Success"] = $"{count} member(s) transferred successfully.";
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is InvalidOperationException ||
            ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Assignments), new { id = sourceTrainerId });
    }
}

