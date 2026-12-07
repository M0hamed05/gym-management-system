namespace GymManagementSystem.Application.Interfaces;

using GymManagementSystem.Application.DTOs.Members;

public interface IMemberService
{
    Task<List<MemberDto>> GetAllAsync();
    Task<MemberDto?> GetByIdAsync(Guid id);
    Task<MemberDto?> SearchAsync(string searchTerm);
    Task<MemberDto> CreateAsync(CreateMemberDto dto);
    Task<MemberDto> UpdateAsync(Guid id, UpdateMemberDto dto);
    Task<bool> DeactivateAsync(Guid id);
}
