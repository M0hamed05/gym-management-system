using GymManagementSystem.Application.DTOs.Finance;
namespace GymManagementSystem.Application.Interfaces;
public interface IExpenseService
{
    Task<ExpenseDto> CreateAsync(CreateExpenseDto dto);
    Task<List<ExpenseDto>> GetAllAsync(DateTime from, DateTime to);
}
