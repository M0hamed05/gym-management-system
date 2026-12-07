using GymManagementSystem.Application.DTOs.Finance;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class ExpenseService : IExpenseService
{
    private readonly ApplicationDbContext _db;
    public ExpenseService(ApplicationDbContext db) => _db = db;

    public async Task<ExpenseDto> CreateAsync(CreateExpenseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Category) || string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Expense category and description are required.");
        if (dto.Amount <= 0) throw new ArgumentException("Expense amount must be positive.");

        var shift = await _db.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed);
        if (shift == null) throw new InvalidOperationException("Open a cash shift before recording an expense.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var expense = new Expense
        {
            Category = dto.Category.Trim(),
            Description = dto.Description.Trim(),
            Amount = dto.Amount,
            PaidTo = dto.PaidTo?.Trim(),
            Notes = dto.Notes?.Trim()
        };
        _db.Expenses.Add(expense);
        _db.CashTransactions.Add(new CashTransaction
        {
            Type = "Expense", Category = expense.Category,
            Description = expense.Description, Amount = expense.Amount,
            SourceType = "Expense", ReferenceId = expense.Id.ToString(),
            CashShiftId = shift.Id
        });
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new ExpenseDto
        {
            Id = expense.Id, Category = expense.Category,
            Description = expense.Description, Amount = expense.Amount,
            ExpenseDate = expense.ExpenseDate, PaidTo = expense.PaidTo
        };
    }

    public async Task<List<ExpenseDto>> GetAllAsync(DateTime from, DateTime to)
    {
        return await _db.Expenses.AsNoTracking()
            .Where(x => x.ExpenseDate >= from && x.ExpenseDate < to)
            .OrderByDescending(x => x.ExpenseDate)
            .Select(x => new ExpenseDto
            {
                Id = x.Id, Category = x.Category, Description = x.Description,
                Amount = x.Amount, ExpenseDate = x.ExpenseDate, PaidTo = x.PaidTo
            }).ToListAsync();
    }
}
