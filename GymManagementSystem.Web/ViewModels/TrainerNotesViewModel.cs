using GymManagementSystem.Application.DTOs.Trainers;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace GymManagementSystem.Web.ViewModels;
public class TrainerNotesViewModel
{
    public Guid? SelectedMemberId { get; set; }
    public Guid? SelectedTrainerId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsManager { get; set; }
    public string? Message { get; set; }
    public List<SelectListItem> Members { get; set; } = new();
    public List<SelectListItem> Trainers { get; set; } = new();
    public List<TrainerNoteDto> Notes { get; set; } = new();
}
