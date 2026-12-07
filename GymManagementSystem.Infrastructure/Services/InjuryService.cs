using GymManagementSystem.Application.DTOs.Injuries;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Domain.Enums;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Infrastructure.Services;
public class InjuryService : IInjuryService
{
    private readonly ApplicationDbContext _context;
    public InjuryService(ApplicationDbContext context)
    {
        _context = context;
    }
    private static InjuryDto Map(InjuryRecord x) => new()
    {
        Id = x.Id,
        MemberId = x.MemberId,
        MemberName = x.Member.FullName,
        TrainerId = x.TrainerId,
        TrainerName = x.Trainer?.FullName,
        Description = x.Description,
        Severity = x.Severity,
        Status = x.Status,
        InjuryDate = x.InjuryDate,
        RecordedAt = x.RecordedAt,
        RecoveryDate = x.RecoveryDate,
        TreatmentNotes = x.TreatmentNotes
    };
    public async Task<InjuryDto> CreateAsync(CreateInjuryDto dto)
    {
        if (dto.MemberId == Guid.Empty || string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Member and injury description are required.");
        if (!Enum.IsDefined(typeof(InjurySeverity), dto.Severity))
            throw new ArgumentException("Invalid injury severity.");
        var memberExists = await _context.Members
            .AnyAsync(x => x.Id == dto.MemberId && x.IsActive);
        if (!memberExists)
            throw new KeyNotFoundException("Active member not found.");
        if (dto.TrainerId.HasValue &&
            !await _context.Trainers.AnyAsync(x => x.Id == dto.TrainerId.Value))
            throw new KeyNotFoundException("Trainer not found.");
        var injuryDate = dto.InjuryDate?.ToUniversalTime() ?? DateTime.UtcNow;
        if (injuryDate > DateTime.UtcNow.AddMinutes(5))
            throw new ArgumentException("Injury date cannot be in the future.");
        var record = new InjuryRecord
        {
            MemberId = dto.MemberId,
            TrainerId = dto.TrainerId,
            Description = dto.Description.Trim(),
            Severity = dto.Severity,
            InjuryDate = injuryDate,
            RecordedAt = DateTime.UtcNow,
            TreatmentNotes = string.IsNullOrWhiteSpace(dto.TreatmentNotes)
                ? null : dto.TreatmentNotes.Trim()
        };
        _context.InjuryRecords.Add(record);
        await _context.SaveChangesAsync();
        return await GetByIdAsync(record.Id)
            ?? throw new InvalidOperationException("Could not load injury.");
    }
    public async Task<List<InjuryDto>> GetMemberInjuriesAsync(Guid memberId)
    {
        var records = await _context.InjuryRecords
            .AsNoTracking()
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.RecordedAt)
            .ToListAsync();
        return records.Select(Map).ToList();
    }
    public async Task<InjuryDto?> GetByIdAsync(Guid id)
    {
        var record = await _context.InjuryRecords
            .AsNoTracking()
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .FirstOrDefaultAsync(x => x.Id == id);
        return record == null ? null : Map(record);
    }
    public async Task<InjuryDto> UpdateStatusAsync(
        Guid id, InjuryStatus status, string? treatmentNotes)
    {
        if (!Enum.IsDefined(typeof(InjuryStatus), status))
            throw new ArgumentException("Invalid injury status.");
        var record = await _context.InjuryRecords
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException("Injury not found.");
        record.Status = status;
        record.RecoveryDate = status == InjuryStatus.Recovered
            ? record.RecoveryDate ?? DateTime.UtcNow
            : null;
        if (treatmentNotes != null)
            record.TreatmentNotes = treatmentNotes.Trim();
        await _context.SaveChangesAsync();
        return Map(record);
    }
}