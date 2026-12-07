using GymManagementSystem.Application.DTOs.Purchases;

namespace GymManagementSystem.Application.Interfaces;

public interface IPurchaseInvoiceService
{
    Task<IReadOnlyList<PurchaseInvoiceDto>> GetAllAsync();
    Task<PurchaseInvoiceDto?> GetByIdAsync(Guid id);
    Task<PurchaseInvoiceDto> CreateAsync(CreatePurchaseInvoiceDto dto);
}
