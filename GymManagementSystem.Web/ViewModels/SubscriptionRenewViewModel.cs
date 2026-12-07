using System.ComponentModel.DataAnnotations;
namespace GymManagementSystem.Web.ViewModels;
public class SubscriptionRenewViewModel
{
    public Guid SubscriptionId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;
}
