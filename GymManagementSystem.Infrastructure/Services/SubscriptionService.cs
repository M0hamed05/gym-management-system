using GymManagementSystem.Application.DTOs.Subscriptions;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ApplicationDbContext _context;

    public SubscriptionService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static SubscriptionDto Map(MemberSubscription s) => new()
    {
        Id = s.Id,
        MemberId = s.MemberId,
        MemberName = s.Member?.FullName ?? string.Empty,
        MembershipPlanId = s.MembershipPlanId,
        PlanName = s.MembershipPlan?.Name ?? string.Empty,
        StartDate = s.StartDate,
        EndDate = s.EndDate,
        TotalSessions = s.TotalSessions,
        RemainingSessions = s.RemainingSessions,
        Status = s.Status,
        LastFrozenAt = s.LastFrozenAt,
        FreezeStartDate = s.FreezeStartDate,
        FreezeEndDate = s.FreezeEndDate,
        FreezeCount = s.FreezeCount,
        ApprovedDiscountAmount = s.ApprovedDiscountAmount,
        DiscountApprovedBy = s.DiscountApprovedBy,
        DiscountApprovedAt = s.DiscountApprovedAt
    };

    private IQueryable<MemberSubscription> SubscriptionQuery()
    {
        return _context.MemberSubscriptions
            .Include(x => x.Member)
            .Include(x => x.MembershipPlan);
    }

    private static void RefreshStatus(MemberSubscription subscription)
    {
        if (subscription.Status == SubscriptionStatus.Cancelled ||
            subscription.Status == SubscriptionStatus.Frozen)
            return;

        bool timeExpired = subscription.EndDate.HasValue &&
            subscription.EndDate.Value.Date < DateTime.UtcNow.Date;

        bool sessionsExpired = subscription.RemainingSessions.HasValue &&
            subscription.RemainingSessions.Value <= 0;

        if (timeExpired || sessionsExpired)
            subscription.Status = SubscriptionStatus.Expired;
    }

    private async Task ProcessExpiredFreezesAsync()
    {
        var now = DateTime.UtcNow;

        var frozenSubscriptions = await _context.MemberSubscriptions
            .Where(x =>
                x.Status == SubscriptionStatus.Frozen &&
                x.FreezeEndDate.HasValue &&
                x.FreezeEndDate.Value <= now)
            .ToListAsync();

        foreach (var subscription in frozenSubscriptions)
        {
            if (subscription.FreezeStartDate.HasValue &&
                subscription.FreezeEndDate.HasValue)
            {
                int frozenDays = Math.Max(0, (int)Math.Ceiling(
                    (subscription.FreezeEndDate.Value -
                     subscription.FreezeStartDate.Value).TotalDays));

                if (subscription.EndDate.HasValue)
                    subscription.EndDate = subscription.EndDate.Value.AddDays(frozenDays);
            }

            subscription.Status = SubscriptionStatus.Active;
            subscription.FreezeStartDate = null;
            subscription.FreezeEndDate = null;

            RefreshStatus(subscription);
        }

        if (frozenSubscriptions.Count > 0)
            await _context.SaveChangesAsync();
    }

    private static void ValidatePlan(MembershipPlan plan)
    {
        if (plan.Price < 0)
            throw new InvalidOperationException("Plan price cannot be negative.");

        if ((plan.Type == MembershipType.TimeBased ||
             plan.Type == MembershipType.Hybrid) &&
            (!plan.DurationInDays.HasValue || plan.DurationInDays.Value <= 0))
            throw new InvalidOperationException("A valid plan duration is required.");

        if ((plan.Type == MembershipType.SessionBased ||
             plan.Type == MembershipType.Hybrid) &&
            (!plan.TotalSessions.HasValue || plan.TotalSessions.Value <= 0))
            throw new InvalidOperationException("A valid session count is required.");
    }

    private static void ValidateDiscount(
        decimal discount, decimal price, bool approved, string? approvedBy)
    {
        if (discount < 0 || discount > price)
            throw new ArgumentException("Invalid discount amount.");

        if (discount > 0 &&
            (!approved || string.IsNullOrWhiteSpace(approvedBy)))
            throw new InvalidOperationException(
                "Manager approval is required for discounts.");
    }

    public async Task<List<SubscriptionDto>> GetAllAsync()
    {
        await ProcessExpiredFreezesAsync();

        var subscriptions = await SubscriptionQuery()
            .OrderByDescending(x => x.StartDate)
            .ToListAsync();

        foreach (var subscription in subscriptions)
            RefreshStatus(subscription);

        await _context.SaveChangesAsync();

        return subscriptions.Select(Map).ToList();
    }

    public async Task<SubscriptionDto?> GetByIdAsync(Guid id)
    {
        await ProcessExpiredFreezesAsync();

        var subscription = await SubscriptionQuery()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (subscription == null)
            return null;

        RefreshStatus(subscription);
        await _context.SaveChangesAsync();

        return Map(subscription);
    }

    public async Task<SubscriptionDto> CreateAsync(CreateSubscriptionDto dto)
    {
        await ProcessExpiredFreezesAsync();

        var member = await _context.Members
            .FirstOrDefaultAsync(x => x.Id == dto.MemberId && x.IsActive)
            ?? throw new KeyNotFoundException("Active member not found.");

        var plan = await _context.MembershipPlans
            .FirstOrDefaultAsync(x =>
                x.Id == dto.MembershipPlanId && x.IsActive)
            ?? throw new KeyNotFoundException("Active membership plan not found.");

        ValidatePlan(plan);
        ValidateDiscount(
            dto.DiscountAmount,
            plan.Price,
            dto.DiscountManagerApproved,
            dto.DiscountApprovedBy);

        var start = dto.StartDate.Date;

        var subscription = new MemberSubscription
        {
            Id = Guid.NewGuid(),
            MemberId = member.Id,
            MembershipPlanId = plan.Id,
            StartDate = start,
            EndDate = plan.DurationInDays.HasValue
                ? start.AddDays(plan.DurationInDays.Value)
                : null,
            TotalSessions = plan.TotalSessions,
            RemainingSessions = plan.TotalSessions,
            Status = SubscriptionStatus.Active,
            CreatedAt = DateTime.UtcNow,
            ApprovedDiscountAmount = dto.DiscountAmount,
            DiscountApprovedBy = dto.DiscountAmount > 0
                ? dto.DiscountApprovedBy
                : null,
            DiscountApprovedAt = dto.DiscountAmount > 0
                ? DateTime.UtcNow
                : null
        };

        _context.MemberSubscriptions.Add(subscription);
        var cashShift = await _context.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed);
        var collectedAmount = plan.Price - dto.DiscountAmount;
        if (collectedAmount > 0)
        {
            _context.CashTransactions.Add(new CashTransaction
            {
                Type = "Income",
                Category = "Subscription",
                Description = $"Subscription payment - {member.FullName} - {plan.Name}",
                Amount = collectedAmount,
                TransactionDate = DateTime.UtcNow,
                SourceType = "Subscription",
                ReferenceId = subscription.Id.ToString(),
                CashShiftId = cashShift?.Id
            });
        }
        await _context.SaveChangesAsync();

        subscription.Member = member;
        subscription.MembershipPlan = plan;

        return Map(subscription);
    }

    public async Task<SubscriptionDto> RenewAsync(
        Guid subscriptionId, DateTime startDate)
    {
        await ProcessExpiredFreezesAsync();

        var oldSubscription = await SubscriptionQuery()
            .FirstOrDefaultAsync(x => x.Id == subscriptionId)
            ?? throw new KeyNotFoundException("Subscription not found.");

        var plan = oldSubscription.MembershipPlan;

        if (!plan.IsActive)
            throw new InvalidOperationException("Membership plan is inactive.");

        ValidatePlan(plan);

        var start = startDate.Date;

        var renewed = new MemberSubscription
        {
            Id = Guid.NewGuid(),
            MemberId = oldSubscription.MemberId,
            MembershipPlanId = oldSubscription.MembershipPlanId,
            StartDate = start,
            EndDate = plan.DurationInDays.HasValue
                ? start.AddDays(plan.DurationInDays.Value)
                : null,
            TotalSessions = plan.TotalSessions,
            RemainingSessions = plan.TotalSessions,
            Status = SubscriptionStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        _context.MemberSubscriptions.Add(renewed);
        var cashShift = await _context.CashShifts.FirstOrDefaultAsync(x => !x.IsClosed);
        if (plan.Price > 0)
        {
            _context.CashTransactions.Add(new CashTransaction
            {
                Type = "Income",
                Category = "Subscription",
                Description = $"Subscription renewal - {oldSubscription.Member.FullName} - {plan.Name}",
                Amount = plan.Price,
                TransactionDate = DateTime.UtcNow,
                SourceType = "SubscriptionRenewal",
                ReferenceId = renewed.Id.ToString(),
                CashShiftId = cashShift?.Id
            });
        }
        await _context.SaveChangesAsync();

        renewed.Member = oldSubscription.Member;
        renewed.MembershipPlan = plan;

        return Map(renewed);
    }

    public async Task<SubscriptionDto> FreezeAsync(
        Guid subscriptionId, int days, string approvedBy, bool managerApproved)
    {
        await ProcessExpiredFreezesAsync();

        if (days <= 0)
            throw new ArgumentException("Freeze duration must be greater than zero.");

        if (!managerApproved || string.IsNullOrWhiteSpace(approvedBy))
            throw new InvalidOperationException("Manager approval is required.");

        var subscription = await SubscriptionQuery()
            .FirstOrDefaultAsync(x => x.Id == subscriptionId)
            ?? throw new KeyNotFoundException("Subscription not found.");

        RefreshStatus(subscription);

        if (subscription.Status != SubscriptionStatus.Active)
            throw new InvalidOperationException("Only active subscriptions can be frozen.");

        var now = DateTime.UtcNow;

        if (subscription.LastFrozenAt.HasValue &&
            (now - subscription.LastFrozenAt.Value).TotalDays < 60)
            throw new InvalidOperationException(
                "A subscription can only be frozen once every 60 days.");

        subscription.Status = SubscriptionStatus.Frozen;
        subscription.LastFrozenAt = now;
        subscription.FreezeStartDate = now;
        subscription.FreezeEndDate = now.AddDays(days);
        subscription.FreezeCount++;

        await _context.SaveChangesAsync();

        return Map(subscription);
    }

    public async Task<SubscriptionDto> UnfreezeAsync(Guid subscriptionId)
    {
        var subscription = await SubscriptionQuery()
            .FirstOrDefaultAsync(x => x.Id == subscriptionId)
            ?? throw new KeyNotFoundException("Subscription not found.");

        if (subscription.Status != SubscriptionStatus.Frozen ||
            !subscription.FreezeStartDate.HasValue)
            throw new InvalidOperationException("Subscription is not frozen.");

        var now = DateTime.UtcNow;

        int frozenDays = Math.Max(0, (int)Math.Ceiling(
            (now - subscription.FreezeStartDate.Value).TotalDays));

        if (subscription.EndDate.HasValue)
            subscription.EndDate = subscription.EndDate.Value.AddDays(frozenDays);

        subscription.Status = SubscriptionStatus.Active;
        subscription.FreezeStartDate = null;
        subscription.FreezeEndDate = null;

        RefreshStatus(subscription);
        await _context.SaveChangesAsync();

        return Map(subscription);
    }

    public async Task<List<SubscriptionDto>> GetExpiringAsync(int withinDays = 3)
    {
        await ProcessExpiredFreezesAsync();

        if (withinDays < 0)
            throw new ArgumentException("Days cannot be negative.");

        var today = DateTime.UtcNow.Date;
        var limit = today.AddDays(withinDays);

        var subscriptions = await SubscriptionQuery()
            .Where(x =>
                x.Status == SubscriptionStatus.Active &&
                x.EndDate.HasValue &&
                x.EndDate.Value >= today &&
                x.EndDate.Value <= limit)
            .OrderBy(x => x.EndDate)
            .ToListAsync();

        foreach (var subscription in subscriptions)
            RefreshStatus(subscription);

        await _context.SaveChangesAsync();

        return subscriptions
            .Where(x => x.Status == SubscriptionStatus.Active)
            .Select(Map)
            .ToList();
    }

    public async Task<bool> CancelAsync(Guid subscriptionId)
    {
        var subscription = await _context.MemberSubscriptions
            .FirstOrDefaultAsync(x => x.Id == subscriptionId);

        if (subscription == null)
            return false;

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.FreezeStartDate = null;
        subscription.FreezeEndDate = null;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<SubscriptionDto> ConsumeSessionAsync(Guid subscriptionId)
    {
        await ProcessExpiredFreezesAsync();

        var subscription = await SubscriptionQuery()
            .FirstOrDefaultAsync(x => x.Id == subscriptionId)
            ?? throw new KeyNotFoundException("Subscription not found.");

        RefreshStatus(subscription);

        if (subscription.Status != SubscriptionStatus.Active)
            throw new InvalidOperationException(
                "Only active subscriptions can consume sessions.");

        if (!subscription.RemainingSessions.HasValue)
            throw new InvalidOperationException(
                "This subscription does not use a session balance.");

        if (subscription.RemainingSessions.Value <= 0)
            throw new InvalidOperationException("No remaining sessions.");

        subscription.RemainingSessions--;

        RefreshStatus(subscription);
        await _context.SaveChangesAsync();

        return Map(subscription);
    }
}
