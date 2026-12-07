using GymManagementSystem.Application.DTOs.Suppliers;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class SupplierService : ISupplierService
{
    private readonly ApplicationDbContext _context;

    public SupplierService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SupplierDto>> GetAllAsync()
    {
        return await _context.Suppliers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => MapToDto(x))
            .ToListAsync();
    }

    public async Task<SupplierDto?> GetByIdAsync(Guid id)
    {
        var supplier = await _context.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return supplier == null ? null : MapToDto(supplier);
    }

    public async Task<SupplierDto> CreateAsync(CreateSupplierDto dto)
    {
        ValidateName(dto.Name);

        var supplier = new Supplier
        {
            Name = dto.Name.Trim(),
            Phone = Normalize(dto.Phone),
            Email = Normalize(dto.Email),
            Address = Normalize(dto.Address),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        return MapToDto(supplier);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateSupplierDto dto)
    {
        ValidateName(dto.Name);

        var supplier = await _context.Suppliers.FindAsync(id);

        if (supplier == null)
            return false;

        supplier.Name = dto.Name.Trim();
        supplier.Phone = Normalize(dto.Phone);
        supplier.Email = Normalize(dto.Email);
        supplier.Address = Normalize(dto.Address);
        supplier.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);

        if (supplier == null)
            return false;

        supplier.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    private static void ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Supplier name is required.");

        if (name.Trim().Length > 150)
            throw new ArgumentException("Supplier name cannot exceed 150 characters.");
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static SupplierDto MapToDto(Supplier supplier)
    {
        return new SupplierDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address,
            IsActive = supplier.IsActive
        };
    }
}
