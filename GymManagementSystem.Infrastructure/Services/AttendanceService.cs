using GymManagementSystem.Application.DTOs.Attendance;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _context;

    public AttendanceService(ApplicationDbContext context)
    {
        _context = context;
    }
    private static DateOnly TodayInEgypt()
    {
        TimeZoneInfo zone;
        try { zone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time"); }
        catch (TimeZoneNotFoundException) { zone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo"); }
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone));
    }

    private static AttendanceDto Map(AttendanceRecord record)
    {
        return new AttendanceDto
        {
            Id = record.Id,
            MemberId = record.MemberId,
            MemberName = record.Member.FullName,
            Phone = record.Member.Phone,
            CheckInTime = record.CheckInTime,
            CheckOutTime = record.CheckOutTime,
            AttendanceDate = record.AttendanceDate,
            Notes = record.Notes
        };
    }

    // Auto-close any open sessions from previous days (end-of-day = 23:59:59 local-day in UTC approximation -> mark checkout at day end)
    public async Task<int> CloseStaleOpenSessionsAsync()
    {
        var today = TodayInEgypt();
        var stale = await _context.AttendanceRecords
            .Where(x => x.CheckOutTime == null && x.AttendanceDate < today)
            .ToListAsync();
        if (stale.Count == 0) return 0;
        foreach (var r in stale)
        {
            // mark as auto-closed at end of that attendance day (UTC midnight of next day minus 1 second)
            var endOfDayLocal = r.AttendanceDate.ToDateTime(new TimeOnly(23, 59, 59));
            r.CheckOutTime = DateTime.SpecifyKind(endOfDayLocal, DateTimeKind.Utc);
            r.Notes = string.IsNullOrWhiteSpace(r.Notes) ? "Auto-closed (session ended)" : r.Notes + " | Auto-closed";
        }
        await _context.SaveChangesAsync();
        return stale.Count;
    }

    public async Task<AttendanceDto> CheckInAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            throw new ArgumentException("Enter a barcode, name, phone, or member ID.");

        searchTerm = searchTerm.Trim();
        await CloseStaleOpenSessionsAsync();
        var today = TodayInEgypt();

        var members = _context.Members.Where(x => x.IsActive);

        Guid memberId;
        if (Guid.TryParse(searchTerm, out var parsedId))
        {
            memberId = await members
                .Where(x => x.Id == parsedId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
        }
        else
        {
            memberId = await members
                .Where(x => x.Barcode == searchTerm || x.Phone == searchTerm ||
                            x.FullName.Contains(searchTerm))
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
        }

        if (memberId == Guid.Empty)
            throw new KeyNotFoundException("Active member was not found.");

        var todayStart = today.ToDateTime(TimeOnly.MinValue);
        var hasActiveSubscription = await _context.MemberSubscriptions
            .AnyAsync(x =>
                x.MemberId == memberId &&
                x.Status == Domain.Enums.SubscriptionStatus.Active &&
                (!x.EndDate.HasValue || x.EndDate.Value.Date >= todayStart) &&
                (!x.RemainingSessions.HasValue || x.RemainingSessions.Value > 0));

        if (!hasActiveSubscription)
            throw new InvalidOperationException("The member does not have an active subscription.");

        var alreadyCheckedIn = await _context.AttendanceRecords
            .AnyAsync(x => x.MemberId == memberId && x.AttendanceDate == today);

        if (alreadyCheckedIn)
            throw new InvalidOperationException("This member has already checked in today.");

        var record = new AttendanceRecord
        {
            MemberId = memberId,
            CheckInTime = DateTime.UtcNow,
            AttendanceDate = today
        };

        _context.AttendanceRecords.Add(record);
        await _context.SaveChangesAsync();

        var saved = await _context.AttendanceRecords
            .Include(x => x.Member)
            .FirstAsync(x => x.Id == record.Id);

        return Map(saved);
    }

    public async Task<AttendanceDto> CheckOutAsync(Guid memberId)
    {
        await CloseStaleOpenSessionsAsync();
        var today = TodayInEgypt();

        var record = await _context.AttendanceRecords
            .Include(x => x.Member)
            .FirstOrDefaultAsync(x => x.MemberId == memberId && x.AttendanceDate == today);

        if (record == null)
            throw new KeyNotFoundException("Today's attendance record was not found.");

        if (record.CheckOutTime.HasValue)
            throw new InvalidOperationException("This member has already checked out.");

        record.CheckOutTime = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Map(record);
    }

    public async Task<List<AttendanceDto>> GetTodayAsync()
    {
        await CloseStaleOpenSessionsAsync();
        var today = TodayInEgypt();
        var records = await _context.AttendanceRecords
            .AsNoTracking()
            .Include(x => x.Member)
            .Where(x => x.AttendanceDate == today)
            .OrderByDescending(x => x.CheckInTime)
            .ToListAsync();
        return records.Select(Map).ToList();
    }

    public async Task<int> GetCurrentOccupancyAsync()
    {
        await CloseStaleOpenSessionsAsync();
        var today = TodayInEgypt();
        return await _context.AttendanceRecords
            .CountAsync(x => x.AttendanceDate == today && x.CheckOutTime == null);
    }

    public async Task<List<AttendanceDto>> GetByFilterAsync(DateOnly? date, string mode)
    {
        await CloseStaleOpenSessionsAsync();
        var today = TodayInEgypt();
        var q = _context.AttendanceRecords.AsNoTracking().Include(x => x.Member).AsQueryable();

        if (date.HasValue)
            q = q.Where(x => x.AttendanceDate == date.Value);
        else if (mode == "inside")
            q = q.Where(x => x.AttendanceDate == today); // inside today by default

        if (mode == "inside")
            q = q.Where(x => x.CheckOutTime == null && x.AttendanceDate == today);
        else if (mode == "completed")
            q = q.Where(x => x.CheckOutTime != null);
        // "all" = no status filter

        // default behavior: show today when no date and mode not all
        if (!date.HasValue && mode == "all")
            q = q.Where(x => x.AttendanceDate == today);

        var records = await q.OrderByDescending(x => x.AttendanceDate).ThenByDescending(x => x.CheckInTime).ToListAsync();
        return records.Select(Map).ToList();
    }
}
