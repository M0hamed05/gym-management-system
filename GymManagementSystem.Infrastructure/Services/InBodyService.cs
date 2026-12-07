using GymManagementSystem.Application.DTOs.InBody;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class InBodyService : IInBodyService
{
    private readonly ApplicationDbContext _context;

    public InBodyService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static InBodyRecordDto Map(InBodyRecord x)
    {
        return new InBodyRecordDto
        {
            Id = x.Id,
            MemberId = x.MemberId,
            MemberName = x.Member.FullName,
            MeasurementDate = x.MeasurementDate,
            Weight = x.Weight,
            Height = x.Height,
            BodyFatPercentage = x.BodyFatPercentage,
            MuscleMass = x.MuscleMass,
            BMI = x.BMI,
            Notes = x.Notes
        };
    }

    public async Task<InBodyRecordDto> CreateAsync(CreateInBodyRecordDto dto)
    {
        var memberExists = await _context.Members
            .AnyAsync(x => x.Id == dto.MemberId && x.IsActive);

        if (!memberExists)
            throw new KeyNotFoundException("Active member not found.");

        if (dto.Weight is <= 0 || dto.Height is <= 0 || dto.MuscleMass is < 0 ||
            dto.BodyFatPercentage is < 0 or > 100)
            throw new ArgumentException("One or more body measurements are invalid.");

        var latest = await _context.InBodyRecords
            .Where(x => x.MemberId == dto.MemberId)
            .OrderByDescending(x => x.MeasurementDate)
            .FirstOrDefaultAsync();

        var now = DateTime.UtcNow;

        if (latest != null && latest.MeasurementDate > now.AddMonths(-3))
            throw new InvalidOperationException(
                "A new InBody measurement is allowed every 3 months.");

        decimal? bmi = null;
        if (dto.Weight.HasValue && dto.Height.HasValue)
        {
            var heightInMeters = dto.Height.Value / 100m;
            bmi = Math.Round(
                dto.Weight.Value / (heightInMeters * heightInMeters), 2);
        }

        var record = new InBodyRecord
        {
            MemberId = dto.MemberId,
            MeasurementDate = now,
            Weight = dto.Weight,
            Height = dto.Height,
            BodyFatPercentage = dto.BodyFatPercentage,
            MuscleMass = dto.MuscleMass,
            BMI = bmi,
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim()
        };

        _context.InBodyRecords.Add(record);
        await _context.SaveChangesAsync();

        await _context.Entry(record).Reference(x => x.Member).LoadAsync();
        return Map(record);
    }

    public async Task<List<InBodyRecordDto>> GetMemberRecordsAsync(Guid memberId)
    {
        var records = await _context.InBodyRecords
            .AsNoTracking()
            .Include(x => x.Member)
            .Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.MeasurementDate)
            .ToListAsync();

        return records.Select(Map).ToList();
    }

    public async Task<InBodyRecordDto?> GetLatestAsync(Guid memberId)
    {
        var record = await _context.InBodyRecords
            .AsNoTracking()
            .Include(x => x.Member)
            .Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.MeasurementDate)
            .FirstOrDefaultAsync();

        return record == null ? null : Map(record);
    }
}
