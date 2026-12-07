using System.Data;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Web.Controllers;

[Authorize(Roles = "GymManager")]
public class StaffAccountsController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;

    public StaffAccountsController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    [HttpGet]
    public IActionResult Create(string? jobTitle = null)
        => View(new CreateStaffAccountViewModel
        {
            JobTitle = EmployeeJobTitles.All.Contains(jobTitle ?? "")
                ? jobTitle!
                : string.Empty
        });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStaffAccountViewModel model)
    {
        var selectedJobTitle = EmployeeJobTitles.All.FirstOrDefault(x =>
            string.Equals(x, model.JobTitle?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (selectedJobTitle == null)
            ModelState.AddModelError(nameof(model.JobTitle), "Select a valid job title.");

        var isTrainer = selectedJobTitle == "Trainer";
        if (isTrainer && model.MaxMembersCapacity <= 0)
            ModelState.AddModelError(nameof(model.MaxMembersCapacity), "Trainer capacity must be greater than zero.");
        if (!isTrainer)
            model.MaxMembersCapacity = 0;

        var email = model.Email?.Trim().ToLowerInvariant();
        var phone = model.Phone?.Trim();

        if (!ModelState.IsValid)
            return View(model);

        if (await _userManager.FindByEmailAsync(email!) != null)
        {
            ModelState.AddModelError(nameof(model.Email), "This email is already registered.");
            return View(model);
        }

        var roleName = isTrainer
            ? "Trainer"
            : selectedJobTitle == "Receptionist" ? "Receptionist" : "Staff";

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        IdentityUser? user = null;
        try
        {
            if (await _context.Employees.AnyAsync(x => x.Phone == phone) ||
                await _context.Trainers.AnyAsync(x => x.Phone == phone))
                throw new InvalidOperationException("This phone number is already registered.");

            if (await _userManager.FindByEmailAsync(email!) != null)
                throw new InvalidOperationException("This email is already registered.");

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(x => x.Description)));
            }

            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                PhoneNumber = phone,
                EmailConfirmed = true
            };
            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(x => x.Description)));

            var roleAddResult = await _userManager.AddToRoleAsync(user, roleName);
            if (!roleAddResult.Succeeded)
                throw new InvalidOperationException(string.Join("; ", roleAddResult.Errors.Select(x => x.Description)));

            var employee = new Employee
            {
                FullName = model.FullName.Trim(),
                Phone = phone!,
                JobTitle = selectedJobTitle!,
                BaseSalary = model.BaseSalary,
                IdentityUserId = user.Id,
                IsActive = true
            };
            _context.Employees.Add(employee);

            if (isTrainer)
            {
                _context.Trainers.Add(new Trainer
                {
                    FullName = employee.FullName,
                    Phone = employee.Phone,
                    Email = email,
                    IdentityUserId = user.Id,
                    Employee = employee,
                    MaxMembersCapacity = model.MaxMembersCapacity,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] = isTrainer
                ? "Trainer account, employee profile, and salary record were created successfully."
                : "Staff account and employee profile were created successfully.";
            return RedirectToAction("Index", "ManagerOperations", new { tab = "tab-payroll" });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            if (user != null)
            {
                var persistedUser = await _userManager.FindByIdAsync(user.Id);
                if (persistedUser != null)
                    await _userManager.DeleteAsync(persistedUser);
            }
            model.Password = string.Empty;
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();
        var trainer = await _context.Trainers.FirstOrDefaultAsync(x => x.EmployeeId == id);
        return View(new EditStaffViewModel { Id = id, FullName = employee.FullName, Phone = employee.Phone,
            BaseSalary = employee.BaseSalary, MaxMembersCapacity = trainer?.MaxMembersCapacity ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditStaffViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var employee = await _context.Employees.FindAsync(model.Id);
        if (employee == null) return NotFound();
        if (await _context.Employees.AnyAsync(x => x.Id != model.Id && x.Phone == model.Phone.Trim()) ||
            await _context.Trainers.AnyAsync(x => x.EmployeeId != model.Id && x.Phone == model.Phone.Trim()))
        { ModelState.AddModelError(nameof(model.Phone), "Phone number is already in use."); return View(model); }
        employee.FullName = model.FullName.Trim(); employee.Phone = model.Phone.Trim(); employee.BaseSalary = model.BaseSalary;
        var trainer = await _context.Trainers.FirstOrDefaultAsync(x => x.EmployeeId == model.Id);
        if (trainer != null)
        {
            if (model.MaxMembersCapacity <= 0) { ModelState.AddModelError(nameof(model.MaxMembersCapacity), "Trainer capacity must be greater than zero."); return View(model); }
            trainer.FullName = employee.FullName; trainer.Phone = employee.Phone; trainer.MaxMembersCapacity = model.MaxMembersCapacity;
        }
        if (!string.IsNullOrWhiteSpace(employee.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(employee.IdentityUserId);
            if (user != null) { user.PhoneNumber = employee.Phone; await _userManager.UpdateAsync(user); }
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = "Employee information updated successfully.";
        return RedirectToAction("Index", "ManagerOperations", new { tab = "tab-payroll" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
        if (employee == null) return NotFound();
        employee.IsActive = false;
        var trainer = await _context.Trainers.FirstOrDefaultAsync(x => x.EmployeeId == id);
        if (trainer != null)
        {
            trainer.IsActive = false;
            var assignments = await _context.TrainerAssignments.Where(x => x.TrainerId == trainer.Id && x.IsActive).ToListAsync();
            foreach (var assignment in assignments) assignment.IsActive = false;
        }
        if (!string.IsNullOrWhiteSpace(employee.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(employee.IdentityUserId);
            if (user != null)
            {
                user.LockoutEnabled = true;
                user.LockoutEnd = DateTimeOffset.MaxValue;
                await _userManager.UpdateAsync(user);
            }
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = "Employee access disabled. Historical payroll and attendance data were preserved.";
        return RedirectToAction("Index", "ManagerOperations", new { tab = "tab-payroll" });
    }

}
