using GymManagementSystem.Infrastructure.Persistence;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager")]
public class AuditLogsController : Controller
{
    private const int PageSize = 50;
    private readonly ApplicationDbContext _context;
    public AuditLogsController(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index(
        string? search,
        string? operation,
        DateTime? fromDate,
        DateTime? toDate,
        int page = 1)
    {
        page = Math.Max(1, page);
        var query = _context.AuditLogs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x =>
                (x.UserName != null && x.UserName.Contains(search)) ||
                x.EntityName.Contains(search) ||
                x.EntityId.Contains(search));
        }
        if (!string.IsNullOrWhiteSpace(operation))
        {
            query = query.Where(x => x.Action == operation);
        }
        if (fromDate.HasValue)
        {
            var start = fromDate.Value.Date;
            query = query.Where(x => x.OccurredAt >= start);
        }
        if (toDate.HasValue)
        {
            var endExclusive = toDate.Value.Date.AddDays(1);
            query = query.Where(x => x.OccurredAt < endExclusive);
        }
        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }
        var items = await query
            .OrderByDescending(x => x.OccurredAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
        var model = new AuditLogIndexViewModel
        {
            Items = items,
            Search = search,
            Operation = operation,
            FromDate = fromDate,
            ToDate = toDate,
            Page = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
        return View(model);
    }
}