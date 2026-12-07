using GymManagementSystem.Application.DTOs.Finance;
namespace GymManagementSystem.Application.Interfaces;
public interface IFinanceService
{
    Task RecordIncomeAsync(decimal amount, string category, string description, string sourceType, string referenceId);
    Task<FinanceSummaryDto> GetSummaryAsync(DateTime from, DateTime to);
    Task<List<FinanceTransactionDto>> GetTransactionsAsync(DateTime from, DateTime to);
}
