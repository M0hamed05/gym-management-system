namespace GymManagementSystem.Infrastructure.Services;

using GymManagementSystem.Application.DTOs.Members;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class MemberService : IMemberService
{
    private readonly ApplicationDbContext _context;

    public MemberService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static MemberDto Map(Member m) => new()
    {
        Id = m.Id,
        FullName = m.FullName,
        Phone = m.Phone,
        Email = m.Email,
        BirthDate = m.BirthDate,
        Gender = m.Gender,
        Address = m.Address,
        Barcode = m.Barcode,
        IsActive = m.IsActive,
        CreatedAt = m.CreatedAt
    };

    public async Task<List<MemberDto>> GetAllAsync()
    {
        return await _context.Members.AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new MemberDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Phone = x.Phone,
                Email = x.Email,
                BirthDate = x.BirthDate,
                Gender = x.Gender,
                Address = x.Address,
                Barcode = x.Barcode,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            }).ToListAsync();
    }

    public async Task<MemberDto?> GetByIdAsync(Guid id)
    {
        var member = await _context.Members.FindAsync(id);
        return member == null ? null : Map(member);
    }

    public async Task<MemberDto?> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            throw new ArgumentException("Search term is required.");

        searchTerm = searchTerm.Trim();

        var member = await _context.Members.AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Phone == searchTerm ||
                x.Barcode == searchTerm ||
                x.FullName.Contains(searchTerm) ||
                x.Id.ToString() == searchTerm);

        return member == null ? null : Map(member);
    }

    public async Task<MemberDto> CreateAsync(CreateMemberDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) ||
            string.IsNullOrWhiteSpace(dto.Phone))
            throw new ArgumentException("Name and phone are required.");

        if (await _context.Members.AnyAsync(x => x.Phone == dto.Phone))
            throw new InvalidOperationException("Phone number already exists.");

        var barcode = string.IsNullOrWhiteSpace(dto.Barcode)
            ? "MBR" + Guid.NewGuid().ToString("N").ToUpperInvariant()
            : dto.Barcode.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Barcode) &&
            await _context.Members.AnyAsync(x => x.Barcode == barcode))
            throw new InvalidOperationException("Barcode already exists.");

        while (await _context.Members.AnyAsync(x => x.Barcode == barcode))
            barcode = "MBR" + Guid.NewGuid().ToString("N").ToUpperInvariant();

        var member = new Member
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email,
            BirthDate = dto.BirthDate,
            Gender = dto.Gender,
            Address = dto.Address,
            Barcode = barcode,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        return Map(member);
    }

    public async Task<MemberDto> UpdateAsync(Guid id, UpdateMemberDto dto)
    {
        var member = await _context.Members.FindAsync(id)
            ?? throw new KeyNotFoundException("Member not found.");

        if (string.IsNullOrWhiteSpace(dto.FullName) ||
            string.IsNullOrWhiteSpace(dto.Phone) ||
            string.IsNullOrWhiteSpace(dto.Barcode))
            throw new ArgumentException("Name and phone are required.");

        if (await _context.Members.AnyAsync(x => x.Id != id && x.Phone == dto.Phone))
            throw new InvalidOperationException("Phone number already exists.");

        if (await _context.Members.AnyAsync(x => x.Id != id && x.Barcode == dto.Barcode))
            throw new InvalidOperationException("Barcode already exists.");

        member.FullName = dto.FullName.Trim();
        member.Phone = dto.Phone.Trim();
        member.Email = dto.Email;
        member.BirthDate = dto.BirthDate;
        member.Gender = dto.Gender;
        member.Address = dto.Address;
        member.Barcode = dto.Barcode.Trim();

        await _context.SaveChangesAsync();
        return Map(member);
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return false;

        member.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}

