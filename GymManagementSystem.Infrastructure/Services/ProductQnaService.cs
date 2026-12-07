using GymManagementSystem.Application.DTOs.Products;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class ProductQnaService : IProductQnaService
{
    private readonly ApplicationDbContext _context;
    public ProductQnaService(ApplicationDbContext context) { _context = context; }

    private static ProductQnaDto Map(ProductQna x) => new()
    {
        Id = x.Id,
        ProductId = x.ProductId,
        ProductName = x.Product?.Name ?? string.Empty,
        Question = x.Question,
        Answer = x.Answer,
        CreatedByName = x.CreatedByName,
        CreatedByRole = x.CreatedByRole,
        CreatedAt = x.CreatedAt,
        IsActive = x.IsActive
    };

    public async Task<List<ProductQnaDto>> GetAllAsync(Guid? productId = null, bool includeInactive = false)
    {
        var q = _context.ProductQnas.AsNoTracking().Include(x => x.Product).AsQueryable();
        if (productId.HasValue) q = q.Where(x => x.ProductId == productId.Value);
        if (!includeInactive) q = q.Where(x => x.IsActive && x.Product.IsActive);
        var items = await q.OrderBy(x => x.Product.Name).ThenByDescending(x => x.CreatedAt).ToListAsync();
        return items.Select(Map).ToList();
    }

    public async Task<ProductQnaDto> CreateAsync(Guid productId, string question, string answer, string createdByName, string createdByRole)
    {
        if (string.IsNullOrWhiteSpace(question)) throw new ArgumentException("Question is required.");
        if (string.IsNullOrWhiteSpace(answer)) throw new ArgumentException("Answer is required.");
        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == productId);
        if (product == null) throw new KeyNotFoundException("Product not found.");

        var entity = new ProductQna
        {
            ProductId = productId,
            Question = question.Trim(),
            Answer = answer.Trim(),
            CreatedByName = string.IsNullOrWhiteSpace(createdByName) ? "Staff" : createdByName.Trim(),
            CreatedByRole = string.IsNullOrWhiteSpace(createdByRole) ? "Staff" : createdByRole.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
        _context.ProductQnas.Add(entity);
        await _context.SaveChangesAsync();
        entity.Product = product;
        return Map(entity);
    }

    public async Task<ProductQnaDto> UpdateAsync(Guid id, string question, string answer)
    {
        if (string.IsNullOrWhiteSpace(question)) throw new ArgumentException("Question is required.");
        if (string.IsNullOrWhiteSpace(answer)) throw new ArgumentException("Answer is required.");
        var entity = await _context.ProductQnas.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException("Q&A item not found.");
        entity.Question = question.Trim();
        entity.Answer = answer.Trim();
        await _context.SaveChangesAsync();
        return Map(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.ProductQnas.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException("Q&A item not found.");
        _context.ProductQnas.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
