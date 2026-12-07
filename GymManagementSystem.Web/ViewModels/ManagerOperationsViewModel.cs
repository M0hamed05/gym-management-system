using GymManagementSystem.Application.DTOs.Products;
using GymManagementSystem.Application.DTOs.Sales;
using GymManagementSystem.Application.DTOs.Purchases;
using GymManagementSystem.Application.DTOs.Suppliers;
using GymManagementSystem.Application.DTOs.SalesReturns;
using GymManagementSystem.Application.DTOs.Finance;
using GymManagementSystem.Application.DTOs.InBody;
using GymManagementSystem.Application.DTOs.Injuries;
using GymManagementSystem.Application.DTOs.Members;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace GymManagementSystem.Web.ViewModels;
public class ManagerOperationsViewModel
{
    public List<ProductDto> Products { get; set; } = new();
    public List<SaleDto> Sales { get; set; } = new();
    public List<PurchaseInvoiceDto> Purchases { get; set; } = new();
    public List<SupplierDto> Suppliers { get; set; } = new();
    public List<SaleReturnDto> Returns { get; set; } = new();
    public List<ExpenseDto> Expenses { get; set; } = new();
    public List<FinanceTransactionDto> Transactions { get; set; } = new();
    public FinanceSummaryDto? FinanceSummary { get; set; }
    public List<EmployeeDto> Employees { get; set; } = new();
    public List<PayrollDto> Payroll { get; set; } = new();
    public CashShiftDto? CurrentShift { get; set; }
    public List<MemberDto> Members { get; set; } = new();
    public List<InBodyRecordDto> InBodyRecords { get; set; } = new();
    public List<InjuryDto> Injuries { get; set; } = new();
    public List<SelectListItem> SaleItemOptions { get; set; } = new();
    public Guid? SelectedMemberId { get; set; }
    public DateTime From { get; set; } = DateTime.Today.AddDays(-30);
    public DateTime To { get; set; } = DateTime.Today;
    public int PayrollMonth { get; set; } = DateTime.Today.Month;
    public int PayrollYear { get; set; } = DateTime.Today.Year;
}
