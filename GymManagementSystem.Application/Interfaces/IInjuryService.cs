using GymManagementSystem.Application.DTOs.Injuries;
using GymManagementSystem.Domain.Enums;
namespace GymManagementSystem.Application.Interfaces;
public interface IInjuryService
{
    Task<InjuryDto> CreateAsync(CreateInjuryDto dto);
    Task<List<InjuryDto>> GetMemberInjuriesAsync(Guid memberId);
    Task<InjuryDto?> GetByIdAsync(Guid id);
    Task<InjuryDto> UpdateStatusAsync(Guid id, InjuryStatus status, string? treatmentNotes);
}