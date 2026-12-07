using GymManagementSystem.Application.DTOs.Finance;
namespace GymManagementSystem.Application.Interfaces;
public interface ICashShiftService
{
    Task<CashShiftDto> OpenAsync(string openedBy, decimal openingBalance);
    Task<CashShiftDto> CloseAsync(string closedBy, decimal actualBalance);
    Task<CashShiftDto?> GetCurrentAsync();
}
