using GymManagementSystem.Application.DTOs.Sales;

namespace GymManagementSystem.Application.Interfaces;

public interface ISaleService
{
    Task<IReadOnlyList<SaleDto>> GetAllAsync();
    Task<SaleDto?> GetByIdAsync(Guid id);
    Task<SaleDto> CreateAsync(CreateSaleDto dto);
}
