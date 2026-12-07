using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Application.DTOs.Sales;
using GymManagementSystem.Application.DTOs.Purchases;
using GymManagementSystem.Application.DTOs.Suppliers;
using GymManagementSystem.Application.DTOs.SalesReturns;
using GymManagementSystem.Application.DTOs.Finance;
using GymManagementSystem.Application.DTOs.InBody;
using GymManagementSystem.Application.DTOs.Injuries;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager,Receptionist")]
public class ManagerOperationsController : Controller
{
    private readonly IProductService _products;
    private readonly ISaleService _sales;
    private readonly IPurchaseInvoiceService _purchases;
    private readonly ISupplierService _suppliers;
    private readonly ISaleReturnService _returns;
    private readonly IFinanceService _finance;
    private readonly IExpenseService _expenses;
    private readonly IPayrollService _payroll;
    private readonly ICashShiftService _cashShifts;
    private readonly IInBodyService _inBody;
    private readonly IInjuryService _injuries;
    private readonly IMemberService _members;
    private readonly ITrainerService _trainers;
    private readonly ApplicationDbContext _db;
    public ManagerOperationsController(
        IProductService products,
        ISaleService sales,
        IPurchaseInvoiceService purchases,
        ISupplierService suppliers,
        ISaleReturnService returns,
        IFinanceService finance,
        IExpenseService expenses,
        IPayrollService payroll,
        ICashShiftService cashShifts,
        IInBodyService inBody,
        IInjuryService injuries,
        IMemberService members,
        ITrainerService trainers,
        ApplicationDbContext db)
    {
        _products = products;
        _sales = sales;
        _purchases = purchases;
        _suppliers = suppliers;
        _returns = returns;
        _finance = finance;
        _expenses = expenses;
        _payroll = payroll;
        _cashShifts = cashShifts;
        _inBody = inBody;
        _injuries = injuries;
        _members = members;
        _trainers = trainers;
        _db = db;
    }
    [HttpGet]
    public async Task<IActionResult> Index(Guid? memberId, DateTime? from, DateTime? to)
    {
        var start = from?.Date ?? DateTime.Today.AddDays(-30);
        var end = to?.Date ?? DateTime.Today;
        if (end < start)
        {
            TempData["Error"] = "The end date must be after the start date.";
            end = start;
        }
        var model = new ManagerOperationsViewModel
        {
            From = start,
            To = end,
            SelectedMemberId = memberId,
            Products = (await _products.GetAllAsync()).ToList(),
            Sales = (await _sales.GetAllAsync()).ToList(),
            Purchases = (await _purchases.GetAllAsync()).ToList(),
            Suppliers = (await _suppliers.GetAllAsync()).ToList(),
            Returns = (await _returns.GetAllAsync()).ToList(),
            Expenses = await _expenses.GetAllAsync(start, end.AddDays(1)),
            Transactions = await _finance.GetTransactionsAsync(start, end.AddDays(1)),
            FinanceSummary = await _finance.GetSummaryAsync(start, end.AddDays(1)),
            Employees = User.IsInRole("GymManager") ? await _payroll.GetEmployeesAsync() : new List<GymManagementSystem.Application.DTOs.Finance.EmployeeDto>(),
            Payroll = User.IsInRole("GymManager") ? await _payroll.GetPayrollAsync(DateTime.Today.Month, DateTime.Today.Year) : new List<GymManagementSystem.Application.DTOs.Finance.PayrollDto>(),
            CurrentShift = await _cashShifts.GetCurrentAsync(),
            Members = (await _members.GetAllAsync()).ToList()
        };
        if (memberId.HasValue && memberId.Value != Guid.Empty)
        {
            model.InBodyRecords = await _inBody.GetMemberRecordsAsync(memberId.Value);
            model.Injuries = await _injuries.GetMemberInjuriesAsync(memberId.Value);
        }
        var saleItems = await _db.Sales
            .Include(s => s.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(s => s.SaleDate)
            .Take(100)
            .ToListAsync();
        model.SaleItemOptions = saleItems
            .SelectMany(s => s.Items.Select(i => new SelectListItem
            {
                Value = i.Id.ToString(),
                Text = $"{s.InvoiceNumber} - {i.Product.Name} (Qty: {i.Quantity})"
            }))
            .ToList();
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSale(decimal discount, decimal paidAmount, Guid? memberId, List<Guid> productIds, List<int> quantities)
    {
        var items = new List<CreateSaleItemDto>();
        if (productIds != null && quantities != null)
        {
            for (var i = 0; i < Math.Min(productIds.Count, quantities.Count); i++)
            {
                if (productIds[i] != Guid.Empty && quantities[i] > 0)
                    items.Add(new CreateSaleItemDto { ProductId = productIds[i], Quantity = quantities[i] });
            }
        }
        if (items.Count == 0)
        {
            TempData["Error"] = "Add at least one valid product to the sale.";
            return RedirectToAction(nameof(Index));
        }
        await _sales.CreateAsync(new CreateSaleDto
        {
            Discount = discount,
            PaidAmount = paidAmount,
            MemberId = memberId,
            Items = items
        });
        TempData["Success"] = "Sale created successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePurchase(Guid supplierId, string? notes, List<Guid> productIds, List<int> quantities, List<decimal> unitCosts)
    {
        var items = new List<CreatePurchaseInvoiceItemDto>();
        if (productIds != null && quantities != null && unitCosts != null)
        {
            var count = Math.Min(productIds.Count, Math.Min(quantities.Count, unitCosts.Count));
            for (var i = 0; i < count; i++)
            {
                if (productIds[i] != Guid.Empty && quantities[i] > 0 && unitCosts[i] >= 0)
                {
                    items.Add(new CreatePurchaseInvoiceItemDto
                    {
                        ProductId = productIds[i],
                        Quantity = quantities[i],
                        UnitCost = unitCosts[i]
                    });
                }
            }
        }
        if (supplierId == Guid.Empty || items.Count == 0)
        {
            TempData["Error"] = "Choose a supplier and add at least one valid purchase item.";
            return RedirectToAction(nameof(Index));
        }
        await _purchases.CreateAsync(new CreatePurchaseInvoiceDto
        {
            SupplierId = supplierId,
            Notes = notes,
            Items = items
        });
        TempData["Success"] = "Purchase invoice created successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSupplier(CreateSupplierDto dto)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.Name))
        {
            TempData["Error"] = "Enter a supplier name.";
            return RedirectToAction(nameof(Index));
        }
        await _suppliers.CreateAsync(dto);
        TempData["Success"] = "Supplier created successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReturn(Guid saleId, Guid saleItemId, int quantity, ReturnItemCondition condition, string? reason)
    {
        if (saleId == Guid.Empty || saleItemId == Guid.Empty || quantity <= 0)
        {
            TempData["Error"] = "Choose a sale item and enter a valid quantity.";
            return RedirectToAction(nameof(Index));
        }
        await _returns.CreateAsync(new CreateSaleReturnDto
        {
            SaleId = saleId,
            Reason = reason,
            Items = new List<CreateSaleReturnItemDto>
            {
                new()
                {
                    SaleItemId = saleItemId,
                    Quantity = quantity,
                    Condition = condition
                }
            }
        });
        TempData["Success"] = "Return recorded successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateExpense(CreateExpenseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Category) ||
            string.IsNullOrWhiteSpace(dto.Description) ||
            dto.Amount <= 0)
        {
            TempData["Error"] = "Enter a category, description and amount greater than zero.";
            return RedirectToAction(nameof(Index));
        }
        await _expenses.CreateAsync(dto);
        TempData["Success"] = "Expense recorded successfully.";
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "GymManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateEmployee()
        => RedirectToAction("Create", "StaffAccounts");

    [Authorize(Roles = "GymManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PaySalary(PaySalaryDto dto)
    {
        if (dto.EmployeeId == Guid.Empty || dto.Month < 1 || dto.Month > 12 ||
            dto.Year < 2000 || dto.Amount <= 0)
        {
            TempData["Error"] = "Enter valid salary payment details.";
            return RedirectToAction(nameof(Index));
        }
        await _payroll.PaySalaryAsync(dto);
        TempData["Success"] = "Salary payment recorded successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OpenCashShift(decimal openingBalance)
    {
        if (openingBalance < 0)
        {
            TempData["Error"] = "Opening balance cannot be negative.";
            return RedirectToAction(nameof(Index));
        }
        await _cashShifts.OpenAsync(User.Identity?.Name ?? "Gym Manager", openingBalance);
        TempData["Success"] = "Cash shift opened successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CloseCashShift(decimal actualBalance)
    {
        if (actualBalance < 0)
        {
            TempData["Error"] = "Actual balance cannot be negative.";
            return RedirectToAction(nameof(Index));
        }
        await _cashShifts.CloseAsync(User.Identity?.Name ?? "Gym Manager", actualBalance);
        TempData["Success"] = "Cash shift closed successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInBody(CreateInBodyRecordDto dto)
    {
        if (dto.MemberId == Guid.Empty)
        {
            TempData["Error"] = "Choose a member.";
            return RedirectToAction(nameof(Index));
        }
        await _inBody.CreateAsync(dto);
        TempData["Success"] = "InBody measurement saved successfully.";
        return RedirectToAction(nameof(Index), new { memberId = dto.MemberId });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInjury(CreateInjuryDto dto)
    {
        if (dto.MemberId == Guid.Empty || string.IsNullOrWhiteSpace(dto.Description))
        {
            TempData["Error"] = "Choose a member and enter the injury description.";
            return RedirectToAction(nameof(Index), new { memberId = dto.MemberId });
        }
        await _injuries.CreateAsync(dto);
        TempData["Success"] = "Injury record created successfully.";
        return RedirectToAction(nameof(Index), new { memberId = dto.MemberId });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateInjuryStatus(Guid id, InjuryStatus status, string? treatmentNotes, Guid memberId)
    {
        if (id == Guid.Empty)
        {
            TempData["Error"] = "Invalid injury record.";
            return RedirectToAction(nameof(Index), new { memberId });
        }
        await _injuries.UpdateStatusAsync(id, status, treatmentNotes);
        TempData["Success"] = "Injury status updated successfully.";
        return RedirectToAction(nameof(Index), new { memberId });
    }
}


