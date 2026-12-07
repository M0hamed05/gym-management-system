using GymManagementSystem.Application.DTOs.Members;
namespace GymManagementSystem.Web.ViewModels;
public class MemberIndexViewModel
{
    public string? Search { get; set; }
    public List<MemberDto> Members { get; set; } = new();
}