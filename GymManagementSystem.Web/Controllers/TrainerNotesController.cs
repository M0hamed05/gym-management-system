using System.Security.Claims;
using GymManagementSystem.Application.DTOs.Trainers;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Infrastructure.Persistence;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager,Trainer")]
public class TrainerNotesController : Controller
{
    private readonly ITrainerService _trainerService;
    private readonly IMemberService _memberService;
    private readonly ApplicationDbContext _context;
    public TrainerNotesController(
        ITrainerService trainerService,
        IMemberService memberService,
        ApplicationDbContext context)
    {
        _trainerService = trainerService;
        _memberService = memberService;
        _context = context;
    }
    [HttpGet]
    public async Task<IActionResult> Index(Guid? memberId, Guid? trainerId)
    {
        var isManager = User.IsInRole("GymManager");
        var model = new TrainerNotesViewModel
        {
            IsManager = isManager,
            SelectedMemberId = memberId,
            SelectedTrainerId = trainerId
        };
        var members = (await _memberService.GetAllAsync())
            .Where(x => x.IsActive)
            .ToList();
        if (isManager)
        {
            var trainers = (await _trainerService.GetAllAsync())
                .Where(x => x.IsActive)
                .ToList();
            model.Members = members.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.FullName,
                Selected = memberId == x.Id
            }).ToList();
            model.Trainers = trainers.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.FullName,
                Selected = trainerId == x.Id
            }).ToList();
            if (memberId.HasValue)
            {
                model.Notes = await _trainerService.GetMemberNotesAsync(memberId.Value);
            }
        }
        else
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var trainer = await _context.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.IdentityUserId == userId && x.IsActive);
            if (trainer == null)
            {
                model.Message = "Your account is not linked to an active trainer profile. Please contact the manager.";
                return View(model);
            }
            model.SelectedTrainerId = trainer.Id;
            var assignments = await _trainerService.GetAssignmentsAsync(trainer.Id);
            var activeAssignments = assignments.Where(x => x.IsActive).ToList();
            var assignedMemberIds = activeAssignments
                .Select(x => x.MemberId)
                .ToHashSet();
            var assignedMembers = members
                .Where(x => assignedMemberIds.Contains(x.Id))
                .ToList();
            model.Members = assignedMembers.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.FullName,
                Selected = memberId == x.Id
            }).ToList();
            if (memberId.HasValue && assignedMemberIds.Contains(memberId.Value))
            {
                model.Notes = (await _trainerService.GetMemberNotesAsync(memberId.Value))
                    .Where(x => x.TrainerId == trainer.Id)
                    .ToList();
            }
            else
            {
                model.SelectedMemberId = null;
            }
        }
        return View(model);
    }
    [Authorize(Roles = "Trainer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(
        Guid memberId,
        Guid? trainerId,
        string content)
    {
        try
        {
            var isManager = User.IsInRole("GymManager");
            Guid actualTrainerId;
            if (isManager)
            {
                if (!trainerId.HasValue)
                    throw new ArgumentException("Please select a trainer.");
                var selectedTrainer = await _trainerService.GetByIdAsync(trainerId.Value);
                if (selectedTrainer == null || !selectedTrainer.IsActive)
                    throw new InvalidOperationException("Please select an active trainer.");
                actualTrainerId = selectedTrainer.Id;
            }
            else
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var trainer = await _context.Trainers
                    .FirstOrDefaultAsync(x =>
                        x.IdentityUserId == userId && x.IsActive);
                if (trainer == null)
                    return Forbid();
                actualTrainerId = trainer.Id;
                var assignments = await _trainerService.GetAssignmentsAsync(actualTrainerId);
                if (!assignments.Any(x => x.MemberId == memberId && x.IsActive))
                    return Forbid();
            }
            var member = await _memberService.GetByIdAsync(memberId);
            if (member == null || !member.IsActive)
                throw new InvalidOperationException("The selected member is not active.");
            await _trainerService.AddNoteAsync(new AddTrainerNoteDto
            {
                MemberId = memberId,
                TrainerId = actualTrainerId,
                Content = content ?? string.Empty
            });
            TempData["Success"] = "Trainer note added successfully.";
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is InvalidOperationException ||
            ex is KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new
        {
            memberId,
            trainerId = User.IsInRole("GymManager") ? trainerId : null
        });
    }
}

