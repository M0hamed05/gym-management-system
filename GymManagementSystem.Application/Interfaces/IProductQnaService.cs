using GymManagementSystem.Application.DTOs.Products;

namespace GymManagementSystem.Application.Interfaces;

public interface IProductQnaService
{
    Task<List<ProductQnaDto>> GetAllAsync(Guid? productId = null, bool includeInactive = false);
    Task<ProductQnaDto> CreateAsync(Guid productId, string question, string answer, string createdByName, string createdByRole);
    Task<ProductQnaDto> UpdateAsync(Guid id, string question, string answer);
    Task DeleteAsync(Guid id);
}
