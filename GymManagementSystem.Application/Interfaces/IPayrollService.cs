using GymManagementSystem.Application.DTOs.Finance;
namespace GymManagementSystem.Application.Interfaces;
public interface IPayrollService
{
    Task<List<EmployeeDto>> GetEmployeesAsync();
    Task<PayrollDto> PaySalaryAsync(PaySalaryDto dto);
    Task<List<PayrollDto>> GetPayrollAsync(int month, int year);
}
