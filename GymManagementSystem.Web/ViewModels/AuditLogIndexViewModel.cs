using GymManagementSystem.Domain.Entities;
namespace GymManagementSystem.Web.ViewModels;
public class AuditLogIndexViewModel
{
    public List<AuditLog> Items { get; set; } = new();
    public string? Search { get; set; }
    public string? Operation { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}