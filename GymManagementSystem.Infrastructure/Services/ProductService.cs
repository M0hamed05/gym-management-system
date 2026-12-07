using GymManagementSystem.Application.DTOs.Products;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .OrderBy(x => x.Name)
            .Select(x => MapToDto(x))
            .ToListAsync();
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        ValidateProduct(
            dto.Name,
            dto.PurchasePrice,
            dto.SellingPrice,
            dto.CurrentStock,
            dto.MinimumStock);

        var categoryExists = await _context.ProductCategories
            .AnyAsync(x => x.Id == dto.CategoryId && x.IsActive);

        if (!categoryExists)
            throw new InvalidOperationException("Product category does not exist or is inactive.");

        await EnsureBarcodeIsUniqueAsync(dto.Barcode);

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Barcode = NormalizeBarcode(dto.Barcode),
            CategoryId = dto.CategoryId,
            PurchasePrice = dto.PurchasePrice,
            SellingPrice = dto.SellingPrice,
            CurrentStock = dto.CurrentStock,
            MinimumStock = dto.MinimumStock,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        await _context.Entry(product)
            .Reference(x => x.Category)
            .LoadAsync();

        return MapToDto(product);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateProductDto dto)
    {
        ValidateProduct(
            dto.Name,
            dto.PurchasePrice,
            dto.SellingPrice,
            0,
            dto.MinimumStock);

        var product = await _context.Products
            .FirstOrDefaultAsync(x => x.Id == id);

        if (product is null)
            return false;

        var categoryExists = await _context.ProductCategories
            .AnyAsync(x => x.Id == dto.CategoryId && x.IsActive);

        if (!categoryExists)
            throw new InvalidOperationException("Product category does not exist or is inactive.");

        await EnsureBarcodeIsUniqueAsync(dto.Barcode, id);

        product.Name = dto.Name.Trim();
        product.Description = dto.Description?.Trim();
        product.Barcode = NormalizeBarcode(dto.Barcode);
        product.CategoryId = dto.CategoryId;
        product.PurchasePrice = dto.PurchasePrice;
        product.SellingPrice = dto.SellingPrice;
        product.MinimumStock = dto.MinimumStock;
        product.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(x => x.Id == id);

        if (product is null)
            return false;

        // Soft delete to preserve sales and inventory history.
        product.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task EnsureBarcodeIsUniqueAsync(
        string? barcode,
        Guid? excludedProductId = null)
    {
        var normalizedBarcode = NormalizeBarcode(barcode);

        if (normalizedBarcode is null)
            return;

        var exists = await _context.Products.AnyAsync(x =>
            x.Barcode == normalizedBarcode &&
            (!excludedProductId.HasValue || x.Id != excludedProductId.Value));

        if (exists)
            throw new InvalidOperationException("This barcode is already assigned to another product.");
    }

    private static void ValidateProduct(
        string name,
        decimal purchasePrice,
        decimal sellingPrice,
        int currentStock,
        int minimumStock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (name.Trim().Length > 150)
            throw new ArgumentException("Product name cannot exceed 150 characters.");

        if (purchasePrice < 0 || sellingPrice < 0)
            throw new ArgumentException("Prices cannot be negative.");

        if (currentStock < 0 || minimumStock < 0)
            throw new ArgumentException("Stock quantities cannot be negative.");
    }

    private static string? NormalizeBarcode(string? barcode)
    {
        return string.IsNullOrWhiteSpace(barcode)
            ? null
            : barcode.Trim();
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Barcode = product.Barcode,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            PurchasePrice = product.PurchasePrice,
            SellingPrice = product.SellingPrice,
            CurrentStock = product.CurrentStock,
            MinimumStock = product.MinimumStock,
            IsActive = product.IsActive
        };
    }
}
