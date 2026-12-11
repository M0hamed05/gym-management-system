using GymManagementSystem.Application.DTOs.Members;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Infrastructure.Persistence;
using System.Data;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager,Receptionist")]
public class MembersController : Controller
{
    private readonly IMemberService _memberService;
    private readonly UserManager<IdentityUser> _users;
    private readonly RoleManager<IdentityRole> _roles;
    private readonly ApplicationDbContext _db;
    public MembersController(IMemberService memberService, UserManager<IdentityUser> users,
        RoleManager<IdentityRole> roles, ApplicationDbContext db)
    { _memberService = memberService; _users = users; _roles = roles; _db = db; }
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var members = await _memberService.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            members = members.Where(x =>
                x.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Phone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Barcode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (x.Email != null && x.Email.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }
        var model = new MemberIndexViewModel
        {
            Search = search,
            Members = members
        };
        return View(model);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View(new MemberFormViewModel());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        try
        {
            var dto = new CreateMemberDto
            {
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                BirthDate = model.BirthDate,
                Gender = model.Gender,
                Address = model.Address,
                Barcode = model.Barcode?.Trim() ?? string.Empty
            };
            if (string.IsNullOrWhiteSpace(model.Email))
                throw new ArgumentException("Email is required to create the member login account.");
            var email = model.Email.Trim().ToLowerInvariant();
            if (await _users.FindByEmailAsync(email) != null)
                throw new InvalidOperationException("This email is already registered.");

            var barcode = model.Barcode?.Trim();
            if (!string.IsNullOrWhiteSpace(barcode) &&
                await _db.Members.AnyAsync(x => x.Barcode == barcode))
                throw new InvalidOperationException("Barcode already exists.");
            if (!await _roles.RoleExistsAsync("Member"))
            {
                var roleResult = await _roles.CreateAsync(new IdentityRole("Member"));
                if (!roleResult.Succeeded) throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(x => x.Description)));
            }
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            IdentityUser? user = null;
            try
            {
                user = new IdentityUser { UserName = email, Email = email, PhoneNumber = model.Phone.Trim(), EmailConfirmed = true };
                var created = await _users.CreateAsync(user, "12345678");
                if (!created.Succeeded) throw new InvalidOperationException(string.Join("; ", created.Errors.Select(x => x.Description)));
                var role = await _users.AddToRoleAsync(user, "Member");
                if (!role.Succeeded) throw new InvalidOperationException(string.Join("; ", role.Errors.Select(x => x.Description)));
                var claim = await _users.AddClaimAsync(user, new System.Security.Claims.Claim("MustChangePassword", "true"));
                if (!claim.Succeeded) throw new InvalidOperationException(string.Join("; ", claim.Errors.Select(x => x.Description)));
                var member = await _memberService.CreateAsync(dto);
                var entity = await _db.Members.FirstAsync(x => x.Id == member.Id);
                entity.IdentityUserId = user.Id;
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                if (user != null) { var persisted = await _users.FindByIdAsync(user.Id); if (persisted != null) await _users.DeleteAsync(persisted); }
                throw;
            }
            TempData["Success"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
    [Authorize(Roles = "GymManager,Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var member = await _memberService.GetByIdAsync(id);
        if (member == null)
            return NotFound();
        var model = new MemberFormViewModel
        {
            FullName = member.FullName,
            Phone = member.Phone,
            Email = member.Email,
            BirthDate = member.BirthDate,
            Gender = member.Gender ?? Gender.Male,
            Address = member.Address,
            Barcode = member.Barcode
        };
        ViewBag.MemberId = id;
        return View(model);
    }
    [Authorize(Roles = "GymManager,Receptionist")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, MemberFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.MemberId = id;
            return View(model);
        }
        try
        {
            var current = await _db.Members.FirstOrDefaultAsync(x => x.Id == id);
            if (current == null) return NotFound();
            var normalizedEmail = model.Email?.Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(normalizedEmail) &&
                await _users.Users.AnyAsync(x => x.Email == normalizedEmail && x.Id != current.IdentityUserId))
                throw new InvalidOperationException("This email is already used by another account.");

            var barcode = string.IsNullOrWhiteSpace(model.Barcode) ? current.Barcode : model.Barcode.Trim();
            if (!string.IsNullOrWhiteSpace(barcode) &&
                await _db.Members.AnyAsync(x => x.Id != id && x.Barcode == barcode))
                throw new InvalidOperationException("Barcode already exists.");

            var dto = new UpdateMemberDto
            {
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                BirthDate = model.BirthDate,
                Gender = model.Gender,
                Address = model.Address,
                Barcode = barcode
            };
            await _memberService.UpdateAsync(id, dto);
            if (!string.IsNullOrWhiteSpace(current.IdentityUserId))
            {
                var identity = await _users.FindByIdAsync(current.IdentityUserId);
                if (identity != null)
                {
                    identity.Email = normalizedEmail;
                    identity.UserName = normalizedEmail;
                    identity.NormalizedEmail = normalizedEmail?.ToUpperInvariant();
                    identity.NormalizedUserName = normalizedEmail?.ToUpperInvariant();
                    identity.PhoneNumber = model.Phone.Trim();
                    var identityResult = await _users.UpdateAsync(identity);
                    if (!identityResult.Succeeded) throw new InvalidOperationException(string.Join("; ", identityResult.Errors.Select(x => x.Description)));
                }
            }
            TempData["Success"] = "Member profile and login account updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.MemberId = id;
            return View(model);
        }
    }
    [Authorize(Roles = "GymManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var member = await _db.Members.FirstOrDefaultAsync(x => x.Id == id);
        if (member == null) { TempData["Error"] = "Member was not found."; return RedirectToAction(nameof(Index)); }
        var result = await _memberService.DeactivateAsync(id);
        if (!string.IsNullOrWhiteSpace(member.IdentityUserId))
        {
            var user = await _users.FindByIdAsync(member.IdentityUserId);
            if (user != null) { user.LockoutEnabled = true; user.LockoutEnd = DateTimeOffset.MaxValue; await _users.UpdateAsync(user); }
        }
        var assignments = await _db.TrainerAssignments.Where(x => x.MemberId == id && x.IsActive).ToListAsync();
        foreach (var assignment in assignments) assignment.IsActive = false;
        await _db.SaveChangesAsync();
        TempData[result ? "Success" : "Error"] = result
            ? "Member removed from active operations and login disabled. Historical records were preserved."
            : "Member was not found.";
        return RedirectToAction(nameof(Index));
    }
}



