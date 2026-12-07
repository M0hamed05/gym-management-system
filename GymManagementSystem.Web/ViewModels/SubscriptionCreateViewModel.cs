using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
namespace GymManagementSystem.Web.ViewModels;
public class SubscriptionCreateViewModel
{
    [Required]
    public Guid MemberId { get; set; }
    [Required]
    public Guid MembershipPlanId { get; set; }
    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;
    [Range(0, 100000000)]
    public decimal DiscountAmount { get; set; }
    public List<SelectListItem> Members { get; set; } = new();
    public List<SelectListItem> Plans { get; set; } = new();
}
