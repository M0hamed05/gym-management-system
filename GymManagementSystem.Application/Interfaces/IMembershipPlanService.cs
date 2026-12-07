namespace GymManagementSystem.Application.Interfaces;

using GymManagementSystem.Application.DTOs.MembershipPlans;

public interface IMembershipPlanService
{
    Task<List<MembershipPlanDto>> GetAllAsync();
    Task<MembershipPlanDto?> GetByIdAsync(Guid id);
    Task<MembershipPlanDto> CreateAsync(CreateMembershipPlanDto dto);
    Task<MembershipPlanDto> UpdateAsync(Guid id, UpdateMembershipPlanDto dto);
    Task<bool> DeactivateAsync(Guid id);
}
