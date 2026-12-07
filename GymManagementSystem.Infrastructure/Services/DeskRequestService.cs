using GymManagementSystem.Application.DTOs.Requests;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class DeskRequestService : IDeskRequestService
{
    private readonly ApplicationDbContext _context;
    private readonly ISubscriptionService _subscriptions;

    public DeskRequestService(ApplicationDbContext context, ISubscriptionService subscriptions)
    {
        _context = context;
        _subscriptions = subscriptions;
    }

    private static DeskRequestDto Map(DeskRequest x) => new()
    {
        Id = x.Id,
        Type = x.Type,
        Status = x.Status,
        MemberId = x.MemberId,
        MemberName = x.Member?.FullName ?? string.Empty,
        SubscriptionId = x.SubscriptionId,
        PlanName = x.Subscription?.MembershipPlan?.Name ?? string.Empty,
        FreezeDays = x.FreezeDays,
        DiscountAmount = x.DiscountAmount,
        Reason = x.Reason,
        RequestedByName = x.RequestedByName,
        RequestedByRole = x.RequestedByRole,
        CreatedAt = x.CreatedAt,
        ResolvedByName = x.ResolvedByName,
        ResolvedAt = x.ResolvedAt,
        ResolutionNote = x.ResolutionNote
    };

    private IQueryable<DeskRequest> Query() => _context.DeskRequests
        .Include(x => x.Member)
        .Include(x => x.Subscription).ThenInclude(s => s.MembershipPlan);

    public async Task<List<DeskRequestDto>> GetAllAsync(DeskRequestStatus? status = null)
    {
        var q = Query().AsQueryable();
        if (status.HasValue) q = q.Where(x => x.Status == status.Value);
        return (await q.OrderByDescending(x => x.CreatedAt).ToListAsync()).Select(Map).ToList();
    }

    public async Task<List<DeskRequestDto>> GetForMemberAsync(Guid memberId)
    {
        var items = await Query().Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync();
        return items.Select(Map).ToList();
    }

    private async Task<MemberSubscription> GetOwnedSubscription(Guid memberId, Guid subscriptionId)
    {
        var memberExists = await _context.Members.AnyAsync(x => x.Id == memberId && x.IsActive);
        if (!memberExists) throw new KeyNotFoundException("Active member not found.");
        return await _context.MemberSubscriptions.Include(x => x.MembershipPlan)
            .FirstOrDefaultAsync(x => x.Id == subscriptionId && x.MemberId == memberId)
            ?? throw new KeyNotFoundException("Subscription not found for this member.");
    }

    public async Task<DeskRequestDto> CreateFreezeRequestAsync(Guid memberId, Guid subscriptionId, int freezeDays, string? reason, string requestedByName, string requestedByRole)
    {
        if (freezeDays <= 0 || freezeDays > 365) throw new ArgumentException("Freeze days must be between 1 and 365.");
        var sub = await GetOwnedSubscription(memberId, subscriptionId);
        if (sub.Status != SubscriptionStatus.Active)
            throw new InvalidOperationException("Only active subscriptions can be frozen.");
        bool duplicate = await _context.DeskRequests.AnyAsync(x => x.SubscriptionId == subscriptionId && x.Type == DeskRequestType.FreezeSubscription && x.Status == DeskRequestStatus.Pending);
        if (duplicate) throw new InvalidOperationException("There is already a pending freeze request for this subscription.");

        var req = new DeskRequest
        {
            Type = DeskRequestType.FreezeSubscription,
            Status = DeskRequestStatus.Pending,
            MemberId = memberId,
            SubscriptionId = subscriptionId,
            FreezeDays = freezeDays,
            Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
            RequestedByName = requestedByName,
            RequestedByRole = requestedByRole,
            CreatedAt = DateTime.UtcNow
        };
        _context.DeskRequests.Add(req);
        await _context.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == req.Id));
    }

    public async Task<DeskRequestDto> CreateDiscountRequestAsync(Guid memberId, Guid subscriptionId, decimal discountAmount, string? reason, string requestedByName, string requestedByRole)
    {
        if (discountAmount <= 0) throw new ArgumentException("Discount amount must be greater than zero.");
        var sub = await GetOwnedSubscription(memberId, subscriptionId);
        if (sub.Status == SubscriptionStatus.Cancelled)
            throw new InvalidOperationException("Cannot request discount for a cancelled subscription.");
        var planPrice = sub.MembershipPlan?.Price ?? 0m;
        if (discountAmount > planPrice) throw new ArgumentException("Discount cannot exceed the plan price.");
        bool duplicate = await _context.DeskRequests.AnyAsync(x => x.SubscriptionId == subscriptionId && x.Type == DeskRequestType.Discount && x.Status == DeskRequestStatus.Pending);
        if (duplicate) throw new InvalidOperationException("There is already a pending discount request for this subscription.");

        var req = new DeskRequest
        {
            Type = DeskRequestType.Discount,
            Status = DeskRequestStatus.Pending,
            MemberId = memberId,
            SubscriptionId = subscriptionId,
            DiscountAmount = discountAmount,
            Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
            RequestedByName = requestedByName,
            RequestedByRole = requestedByRole,
            CreatedAt = DateTime.UtcNow
        };
        _context.DeskRequests.Add(req);
        await _context.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == req.Id));
    }

    public async Task<DeskRequestDto> ApproveAsync(Guid requestId, string resolvedByName, string? note = null)
    {
        var req = await Query().FirstOrDefaultAsync(x => x.Id == requestId)
            ?? throw new KeyNotFoundException("Request not found.");
        if (req.Status != DeskRequestStatus.Pending)
            throw new InvalidOperationException("Only pending requests can be approved.");

        if (req.Type == DeskRequestType.FreezeSubscription)
        {
            await _subscriptions.FreezeAsync(req.SubscriptionId, req.FreezeDays ?? 0, resolvedByName, managerApproved: true);
            // reload so we keep same context tracking? FreezeAsync uses same scoped context via DI.
            req = await Query().FirstAsync(x => x.Id == requestId);
        }
        else if (req.Type == DeskRequestType.Discount)
        {
            var sub = await _context.MemberSubscriptions.Include(x => x.MembershipPlan).FirstOrDefaultAsync(x => x.Id == req.SubscriptionId)
                ?? throw new KeyNotFoundException("Subscription not found.");
            var amount = req.DiscountAmount ?? 0m;
            var price = sub.MembershipPlan?.Price ?? 0m;
            if (amount <= 0 || amount > price) throw new InvalidOperationException("Invalid discount amount on request.");
            sub.ApprovedDiscountAmount = amount;
            sub.DiscountApprovedBy = resolvedByName;
            sub.DiscountApprovedAt = DateTime.UtcNow;
        }

        req.Status = DeskRequestStatus.Approved;
        req.ResolvedByName = resolvedByName;
        req.ResolvedAt = DateTime.UtcNow;
        req.ResolutionNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        await _context.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == req.Id));
    }

    public async Task<DeskRequestDto> RejectAsync(Guid requestId, string resolvedByName, string? note = null)
    {
        var req = await Query().FirstOrDefaultAsync(x => x.Id == requestId)
            ?? throw new KeyNotFoundException("Request not found.");
        if (req.Status != DeskRequestStatus.Pending)
            throw new InvalidOperationException("Only pending requests can be rejected.");
        req.Status = DeskRequestStatus.Rejected;
        req.ResolvedByName = resolvedByName;
        req.ResolvedAt = DateTime.UtcNow;
        req.ResolutionNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        await _context.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == req.Id));
    }
}
