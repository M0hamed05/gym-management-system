using GymManagementSystem.Application.DTOs.Trainers;
using GymManagementSystem.Application.DTOs.Members;
namespace GymManagementSystem.Web.ViewModels;
public class TrainerIndexViewModel
{
    public List<TrainerDto> Trainers { get; set; } = new();
    public List<TrainerAccountLinkViewModel> AccountLinks { get; set; } = new();
}
public class TrainerAccountLinkViewModel
{
    public Guid TrainerId { get; set; }
    public string? CurrentUserId { get; set; }
    public string? CurrentEmail { get; set; }
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> AvailableAccounts { get; set; } = new();
}
public class TrainerAssignmentsViewModel
{
    public TrainerDto Trainer { get; set; } = new();
    public List<TrainerAssignmentDto> Assignments { get; set; } = new();
    public List<MemberDto> Members { get; set; } = new();
    public List<TrainerDto> Trainers { get; set; } = new();
}

