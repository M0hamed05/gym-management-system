using GymManagementSystem.Application.DTOs.Finance;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class FinanceService : IFinanceService
{
    private readonly ApplicationDbContext _db;
    public FinanceService(ApplicationDbContext db) => _db = db;

    public async Task RecordIncomeAsync(decimal amount, string category, string description, string sourceType, string referenceId)
    {
        if (amount <= 0) throw new ArgumentException("Income amount must be positive.");
        if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(sourceType) || string.IsNullOrWhiteSpace(referenceId))
            throw new ArgumentException("Income category and source reference are required.");

        var exists = await _db.CashTransactions.AnyAsync(x => x.SourceType == sourceType && x.ReferenceId == referenceId);
        if (exists) throw new InvalidOperationException("This income reference has already been recorded.");

        var shift = await _db.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed);
        if (shift == null) throw new InvalidOperationException("Open a cash shift before recording income.");

        _db.CashTransactions.Add(new CashTransaction
        {
            Type = "Income",
            Category = category.Trim(),
            Description = description.Trim(),
            Amount = amount,
            SourceType = sourceType.Trim(),
            ReferenceId = referenceId,
            CashShiftId = shift.Id
        });
        await _db.SaveChangesAsync();
    }

    public async Task<FinanceSummaryDto> GetSummaryAsync(DateTime from, DateTime to)
    {
        if (to < from) throw new ArgumentException("Invalid date range.");

        var rows = await _db.CashTransactions.AsNoTracking()
            .Where(x => x.TransactionDate >= from && x.TransactionDate < to)
            .ToListAsync();

        var result = new FinanceSummaryDto
        {
            SubscriptionIncome = rows.Where(x => x.Type == "Income" && x.Category == "Subscription").Sum(x => x.Amount),
            SalesIncome = rows.Where(x => x.Type == "Income" && x.Category == "ProductSale").Sum(x => x.Amount),
            OtherIncome = rows.Where(x => x.Type == "Income" && x.Category != "Subscription" && x.Category != "ProductSale").Sum(x => x.Amount),
            TotalExpenses = rows.Where(x => x.Type == "Expense").Sum(x => x.Amount)
        };
        result.TotalIncome = result.SubscriptionIncome + result.SalesIncome + result.OtherIncome;
        result.NetProfit = result.TotalIncome - result.TotalExpenses;
        return result;
    }

    public async Task<List<FinanceTransactionDto>> GetTransactionsAsync(DateTime from, DateTime to)
    {
        return await _db.CashTransactions.AsNoTracking()
            .Where(x => x.TransactionDate >= from && x.TransactionDate < to)
            .OrderByDescending(x => x.TransactionDate)
            .Select(x => new FinanceTransactionDto
            {
                Id = x.Id, Type = x.Type, Category = x.Category,
                Description = x.Description, Amount = x.Amount,
                TransactionDate = x.TransactionDate
            }).ToListAsync();
    }
}
