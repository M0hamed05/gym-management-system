using GymManagementSystem.Application.DTOs.Suppliers;

namespace GymManagementSystem.Application.Interfaces;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierDto>> GetAllAsync();
    Task<SupplierDto?> GetByIdAsync(Guid id);
    Task<SupplierDto> CreateAsync(CreateSupplierDto dto);
    Task<bool> UpdateAsync(Guid id, UpdateSupplierDto dto);
    Task<bool> DeleteAsync(Guid id);
}
