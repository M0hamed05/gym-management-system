using GymManagementSystem.Application.DTOs.InBody;

namespace GymManagementSystem.Application.Interfaces;

public interface IInBodyService
{
    Task<InBodyRecordDto> CreateAsync(CreateInBodyRecordDto dto);
    Task<List<InBodyRecordDto>> GetMemberRecordsAsync(Guid memberId);
    Task<InBodyRecordDto?> GetLatestAsync(Guid memberId);
}
