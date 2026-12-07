namespace GymManagementSystem.Infrastructure.Services;

using GymManagementSystem.Application.DTOs.MembershipPlans;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class MembershipPlanService : IMembershipPlanService
{
    private readonly ApplicationDbContext _context;

    public MembershipPlanService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static void Validate(string name, decimal price, MembershipType type,
        int? duration, int? sessions)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Plan name is required.");

        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        if ((type == MembershipType.TimeBased || type == MembershipType.Hybrid) &&
            (!duration.HasValue || duration <= 0))
            throw new ArgumentException("A positive duration is required for this plan.");

        if ((type == MembershipType.SessionBased || type == MembershipType.Hybrid) &&
            (!sessions.HasValue || sessions <= 0))
            throw new ArgumentException("A positive session count is required for this plan.");
    }

    private static MembershipPlanDto Map(MembershipPlan p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Type = p.Type,
        Price = p.Price,
        DurationInDays = p.DurationInDays,
        TotalSessions = p.TotalSessions,
        IsActive = p.IsActive,
        CreatedAt = p.CreatedAt
    };

    public async Task<List<MembershipPlanDto>> GetAllAsync()
    {
        return await _context.MembershipPlans.AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new MembershipPlanDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Type = x.Type,
                Price = x.Price,
                DurationInDays = x.DurationInDays,
                TotalSessions = x.TotalSessions,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            }).ToListAsync();
    }

    public async Task<MembershipPlanDto?> GetByIdAsync(Guid id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        return plan == null ? null : Map(plan);
    }

    public async Task<MembershipPlanDto> CreateAsync(CreateMembershipPlanDto dto)
    {
        Validate(dto.Name, dto.Price, dto.Type, dto.DurationInDays, dto.TotalSessions);

        var plan = new MembershipPlan
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Description = dto.Description,
            Type = dto.Type,
            Price = dto.Price,
            DurationInDays = dto.DurationInDays,
            TotalSessions = dto.TotalSessions,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.MembershipPlans.Add(plan);
        await _context.SaveChangesAsync();
        return Map(plan);
    }

    public async Task<MembershipPlanDto> UpdateAsync(Guid id, UpdateMembershipPlanDto dto)
    {
        var plan = await _context.MembershipPlans.FindAsync(id)
            ?? throw new KeyNotFoundException("Membership plan not found.");

        Validate(dto.Name, dto.Price, dto.Type, dto.DurationInDays, dto.TotalSessions);

        plan.Name = dto.Name.Trim();
        plan.Description = dto.Description;
        plan.Type = dto.Type;
        plan.Price = dto.Price;
        plan.DurationInDays = dto.DurationInDays;
        plan.TotalSessions = dto.TotalSessions;

        await _context.SaveChangesAsync();
        return Map(plan);
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan == null) return false;

        plan.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
