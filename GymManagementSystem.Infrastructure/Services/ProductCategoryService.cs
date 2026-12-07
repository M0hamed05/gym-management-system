using GymManagementSystem.Application.DTOs.ProductCategories;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class ProductCategoryService : IProductCategoryService
{
    private readonly ApplicationDbContext _context;

    public ProductCategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ProductCategoryDto>> GetAllAsync()
    {
        return await _context.ProductCategories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => MapToDto(x))
            .ToListAsync();
    }

    public async Task<ProductCategoryDto?> GetByIdAsync(Guid id)
    {
        var category = await _context.ProductCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return category == null ? null : MapToDto(category);
    }

    public async Task<ProductCategoryDto> CreateAsync(CreateProductCategoryDto dto)
    {
        ValidateName(dto.Name);

        var name = dto.Name.Trim();

        if (await _context.ProductCategories.AnyAsync(x => x.Name == name))
            throw new InvalidOperationException("A category with this name already exists.");

        var category = new ProductCategory
        {
            Name = name,
            Description = dto.Description?.Trim(),
            IsActive = true
        };

        _context.ProductCategories.Add(category);
        await _context.SaveChangesAsync();

        return MapToDto(category);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateProductCategoryDto dto)
    {
        ValidateName(dto.Name);

        var category = await _context.ProductCategories.FindAsync(id);

        if (category == null)
            return false;

        var name = dto.Name.Trim();

        if (await _context.ProductCategories.AnyAsync(
            x => x.Id != id && x.Name == name))
            throw new InvalidOperationException("A category with this name already exists.");

        category.Name = name;
        category.Description = dto.Description?.Trim();
        category.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var category = await _context.ProductCategories.FindAsync(id);

        if (category == null)
            return false;

        category.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    private static void ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        if (name.Trim().Length > 100)
            throw new ArgumentException("Category name cannot exceed 100 characters.");
    }

    private static ProductCategoryDto MapToDto(ProductCategory category)
    {
        return new ProductCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}
