using GymManagementSystem.Application.DTOs.Requests;
using GymManagementSystem.Domain.Enums;

namespace GymManagementSystem.Application.Interfaces;

public interface IDeskRequestService
{
    Task<List<DeskRequestDto>> GetAllAsync(DeskRequestStatus? status = null);
    Task<List<DeskRequestDto>> GetForMemberAsync(Guid memberId);
    Task<DeskRequestDto> CreateFreezeRequestAsync(Guid memberId, Guid subscriptionId, int freezeDays, string? reason, string requestedByName, string requestedByRole);
    Task<DeskRequestDto> CreateDiscountRequestAsync(Guid memberId, Guid subscriptionId, decimal discountAmount, string? reason, string requestedByName, string requestedByRole);
    Task<DeskRequestDto> ApproveAsync(Guid requestId, string resolvedByName, string? note = null);
    Task<DeskRequestDto> RejectAsync(Guid requestId, string resolvedByName, string? note = null);
}
