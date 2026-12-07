using System.Data;
using System.Security.Claims;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Web.Controllers;
public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _db;
    public AccountController(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext db)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _roleManager = roleManager;
        _db = db;
    }
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null && (await _userManager.GetClaimsAsync(user)).Any(c => c.Type == "MustChangePassword" && c.Value == "true"))
                return RedirectToAction(nameof(ChangePassword));
            if (user != null && await _userManager.IsInRoleAsync(user, "Member"))
                return RedirectToAction("Index", "MemberPortal");
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);
            return RedirectToAction("Index", "Home");
        }
        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, "Account temporarily locked. Try again later.");
        else
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        var model = new RegisterViewModel();
        await LoadAvailableTrainers(model);
        return View(model);
    }
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        await LoadAvailableTrainers(model);
        if (!ModelState.IsValid)
            return View(model);
        if (await _db.Members.AnyAsync(x => x.Phone == model.Phone))
        {
            ModelState.AddModelError(nameof(model.Phone), "This phone number is already registered.");
            return View(model);
        }
        if (model.TrainerId == null)
        {
            ModelState.AddModelError(nameof(model.TrainerId), "Please choose an available trainer.");
            return View(model);
        }
        if (!await _roleManager.RoleExistsAsync("Member"))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole("Member"));
            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }
        }
        await using var transaction = await _db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);
        IdentityUser? user = null;
        try
        {
            var trainer = await _db.Trainers
                .FirstOrDefaultAsync(x => x.Id == model.TrainerId.Value && x.IsActive);
            if (trainer == null)
            {
                ModelState.AddModelError(nameof(model.TrainerId), "The selected trainer is no longer available.");
                await transaction.RollbackAsync();
                await LoadAvailableTrainers(model);
                return View(model);
            }
            var allowedMembers = (int)Math.Floor(trainer.MaxMembersCapacity * 0.8m);
            var currentMembers = await _db.TrainerAssignments
                .CountAsync(x => x.TrainerId == trainer.Id && x.IsActive);
            if (currentMembers >= allowedMembers)
            {
                ModelState.AddModelError(nameof(model.TrainerId), "This trainer has reached the allowed capacity. Please choose another trainer.");
                await transaction.RollbackAsync();
                await LoadAvailableTrainers(model);
                return View(model);
            }
            user = new IdentityUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = model.Phone.Trim(),
                EmailConfirmed = false
            };
            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                await transaction.RollbackAsync();
                return View(model);
            }
            var roleAddResult = await _userManager.AddToRoleAsync(user, "Member");
            if (!roleAddResult.Succeeded)
            {
                foreach (var error in roleAddResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                await transaction.RollbackAsync();
                return View(model);
            }
            var member = new Member
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone.Trim(),
                BirthDate = model.BirthDate,
                Gender = model.Gender,
                Address = model.Address?.Trim(),
                IdentityUserId = user.Id,
                Barcode = "MBR" + Guid.NewGuid().ToString("N"),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _db.Members.Add(member);
            _db.TrainerAssignments.Add(new TrainerAssignment
            {
                MemberId = member.Id,
                TrainerId = trainer.Id,
                AssignedAt = DateTime.UtcNow,
                IsActive = true
            });
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "MemberPortal");
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError(
                string.Empty,
                "Registration could not be completed. Please check your information and try again.");
            await LoadAvailableTrainers(model);
            return View(model);
        }
    }
    private async Task LoadAvailableTrainers(RegisterViewModel model)
    {
        var trainers = await _db.Trainers
            .Where(x => x.IsActive)
            .OrderBy(x => x.FullName)
            .ToListAsync();
        model.AvailableTrainers = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
        foreach (var trainer in trainers)
        {
            var allowed = (int)Math.Floor(trainer.MaxMembersCapacity * 0.8m);
            var assigned = await _db.TrainerAssignments
                .CountAsync(x => x.TrainerId == trainer.Id && x.IsActive);
            if (assigned < allowed)
            {
                model.AvailableTrainers.Add(new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = trainer.Id.ToString(),
                    Text = $"{trainer.FullName} - {allowed - assigned} available places",
                    Selected = model.TrainerId == trainer.Id
                });
            }
        }
    }
    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }
        var claims = await _userManager.GetClaimsAsync(user);
        var forced = claims.Where(c => c.Type == "MustChangePassword").ToList();
        foreach (var claim in forced) await _userManager.RemoveClaimAsync(user, claim);
        await _signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Password changed successfully.";
        return await _userManager.IsInRoleAsync(user, "Member")
            ? RedirectToAction("Index", "MemberPortal")
            : RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Landing");
    }
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
