using GymManagementSystem.Application.DTOs.Finance;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class PayrollService : IPayrollService
{
    private readonly ApplicationDbContext _db;
    public PayrollService(ApplicationDbContext db) => _db = db;

    public async Task<List<EmployeeDto>> GetEmployeesAsync()
    {
        return await _db.Employees.AsNoTracking().OrderBy(x => x.FullName)
            .Select(x => new EmployeeDto
            {
                Id = x.Id, FullName = x.FullName, Phone = x.Phone,
                JobTitle = x.JobTitle, BaseSalary = x.BaseSalary, IsActive = x.IsActive
            }).ToListAsync();
    }

    public async Task<PayrollDto> PaySalaryAsync(PaySalaryDto dto)
    {
        if (dto.Month < 1 || dto.Month > 12 || dto.Year < 2000 || dto.Year > 2100 || dto.Amount <= 0)
            throw new ArgumentException("Invalid payroll month, year, or amount.");

        var employee = await _db.Employees.FirstOrDefaultAsync(x => x.Id == dto.EmployeeId && x.IsActive)
            ?? throw new KeyNotFoundException("Active employee not found.");

        if (await _db.PayrollPayments.AnyAsync(x => x.EmployeeId == dto.EmployeeId && x.PayrollMonth == dto.Month && x.PayrollYear == dto.Year))
            throw new InvalidOperationException("Salary for this employee and month has already been paid.");

        var shift = await _db.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed);
        if (shift == null) throw new InvalidOperationException("Open a cash shift before paying salaries.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var payment = new PayrollPayment
        {
            EmployeeId = employee.Id, PayrollMonth = dto.Month,
            PayrollYear = dto.Year, Amount = dto.Amount, Notes = dto.Notes?.Trim()
        };
        _db.PayrollPayments.Add(payment);
        _db.CashTransactions.Add(new CashTransaction
        {
            Type = "Expense", Category = "Payroll",
            Description = "Salary payment - " + employee.FullName,
            Amount = dto.Amount, SourceType = "Payroll",
            ReferenceId = payment.Id.ToString(), CashShiftId = shift.Id
        });
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new PayrollDto
        {
            Id = payment.Id, EmployeeId = employee.Id, EmployeeName = employee.FullName,
            Month = payment.PayrollMonth, Year = payment.PayrollYear,
            Amount = payment.Amount, PaymentDate = payment.PaymentDate
        };
    }

    public async Task<List<PayrollDto>> GetPayrollAsync(int month, int year)
    {
        return await _db.PayrollPayments.AsNoTracking().Include(x => x.Employee)
            .Where(x => x.PayrollMonth == month && x.PayrollYear == year)
            .OrderBy(x => x.Employee.FullName)
            .Select(x => new PayrollDto
            {
                Id = x.Id, EmployeeId = x.EmployeeId, EmployeeName = x.Employee.FullName,
                Month = x.PayrollMonth, Year = x.PayrollYear,
                Amount = x.Amount, PaymentDate = x.PaymentDate
            }).ToListAsync();
    }
}
