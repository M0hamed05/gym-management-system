using GymManagementSystem.Application.DTOs.Trainers;

namespace GymManagementSystem.Application.Interfaces;

public interface ITrainerService
{
    Task<List<TrainerDto>> GetAllAsync();
    Task<TrainerDto?> GetByIdAsync(Guid id);
    Task<TrainerDto> UpdateAsync(Guid id, UpdateTrainerDto dto);
    Task<bool> DeactivateAsync(Guid id);
    Task<int> TransferMembersAsync(Guid sourceTrainerId, Guid targetTrainerId);
    Task<TrainerAssignmentDto> AssignMemberAsync(Guid trainerId, Guid memberId);
    Task<List<TrainerAssignmentDto>> GetAssignmentsAsync(Guid trainerId);
    Task<TrainerNoteDto> AddNoteAsync(AddTrainerNoteDto dto);
    Task<List<TrainerNoteDto>> GetMemberNotesAsync(Guid memberId);
}
