using GymManagementSystem.Application.DTOs.Subscriptions;
using GymManagementSystem.Application.DTOs.Requests;
namespace GymManagementSystem.Web.ViewModels;
public class SubscriptionIndexViewModel
{
    public List<SubscriptionDto> Subscriptions { get; set; } = new();
    public List<DeskRequestDto> PendingRequests { get; set; } = new();
}
