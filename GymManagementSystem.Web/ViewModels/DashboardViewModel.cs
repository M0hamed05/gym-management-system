namespace GymManagementSystem.Web.ViewModels;
public class DashboardViewModel
{
    public int ActiveMembers { get; set; }
    public int ActiveSubscriptions { get; set; }
    public int ExpiringSubscriptions { get; set; }
    public int TodayAttendance { get; set; }
    public int CurrentlyInside { get; set; }
    public decimal TodaySales { get; set; }
    public decimal TodayExpenses { get; set; }
    public int LowStockProducts { get; set; }
    public int ActiveTrainers { get; set; }
    public DateTime LastUpdated { get; set; }
    public List<EmployeeJobTitleCountViewModel> ActiveEmployeesByJobTitle { get; set; } = new();
}
public class EmployeeJobTitleCountViewModel
{
    public string JobTitle { get; set; } = string.Empty;
    public int Count { get; set; }
}