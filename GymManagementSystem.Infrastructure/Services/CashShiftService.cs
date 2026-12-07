using GymManagementSystem.Application.DTOs.Finance;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class CashShiftService : ICashShiftService
{
    private readonly ApplicationDbContext _db;
    public CashShiftService(ApplicationDbContext db) => _db = db;

    private static CashShiftDto Map(CashShift x) => new()
    {
        Id = x.Id, OpenedBy = x.OpenedBy, OpenedAt = x.OpenedAt,
        OpeningBalance = x.OpeningBalance, IsClosed = x.IsClosed,
        ExpectedClosingBalance = x.ExpectedClosingBalance,
        ActualClosingBalance = x.ActualClosingBalance, Difference = x.Difference
    };

    public async Task<CashShiftDto> OpenAsync(string openedBy, decimal openingBalance)
    {
        if (string.IsNullOrWhiteSpace(openedBy) || openingBalance < 0)
            throw new ArgumentException("Valid cashier name and opening balance are required.");

        if (await _db.CashShifts.AnyAsync(x => !x.IsClosed))
            throw new InvalidOperationException("There is already an open cash shift.");

        var shift = new CashShift
        {
            OpenedBy = openedBy.Trim(),
            OpeningBalance = openingBalance,
            OpenedAt = DateTime.UtcNow
        };
        _db.CashShifts.Add(shift);
        await _db.SaveChangesAsync();
        return Map(shift);
    }

    public async Task<CashShiftDto> CloseAsync(string closedBy, decimal actualBalance)
    {
        if (string.IsNullOrWhiteSpace(closedBy) || actualBalance < 0)
            throw new ArgumentException("Valid cashier name and actual balance are required.");

        var shift = await _db.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed)
            ?? throw new InvalidOperationException("There is no open cash shift.");

        var now = DateTime.UtcNow;

        // Attach any unassigned cash transactions recorded during this shift.
        var unassigned = await _db.CashTransactions
            .Where(x => x.CashShiftId == null &&
                        x.TransactionDate >= shift.OpenedAt &&
                        x.TransactionDate <= now)
            .ToListAsync();

        foreach (var item in unassigned)
            item.CashShiftId = shift.Id;

        var transactions = await _db.CashTransactions
            .Where(x => x.CashShiftId == shift.Id)
            .ToListAsync();

        var income = transactions.Where(x => x.Type == "Income").Sum(x => x.Amount);
        var expenses = transactions.Where(x => x.Type == "Expense").Sum(x => x.Amount);

        shift.ExpectedClosingBalance = shift.OpeningBalance + income - expenses;
        shift.ActualClosingBalance = actualBalance;
        shift.Difference = actualBalance - shift.ExpectedClosingBalance.Value;
        shift.ClosedBy = closedBy.Trim();
        shift.ClosedAt = now;
        shift.IsClosed = true;

        await _db.SaveChangesAsync();
        return Map(shift);
    }

    public async Task<CashShiftDto?> GetCurrentAsync()
    {
        var shift = await _db.CashShifts.AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsClosed);
        return shift == null ? null : Map(shift);
    }
}
