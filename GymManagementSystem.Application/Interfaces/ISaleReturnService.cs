using GymManagementSystem.Application.DTOs.SalesReturns;

namespace GymManagementSystem.Application.Interfaces;

public interface ISaleReturnService
{
    Task<IReadOnlyList<SaleReturnDto>> GetAllAsync();
    Task<SaleReturnDto?> GetByIdAsync(Guid id);
    Task<SaleReturnDto> CreateAsync(CreateSaleReturnDto dto);
}
