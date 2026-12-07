using GymManagementSystem.Application.DTOs.ProductCategories;

namespace GymManagementSystem.Application.Interfaces;

public interface IProductCategoryService
{
    Task<IReadOnlyList<ProductCategoryDto>> GetAllAsync();
    Task<ProductCategoryDto?> GetByIdAsync(Guid id);
    Task<ProductCategoryDto> CreateAsync(CreateProductCategoryDto dto);
    Task<bool> UpdateAsync(Guid id, UpdateProductCategoryDto dto);
    Task<bool> DeleteAsync(Guid id);
}
