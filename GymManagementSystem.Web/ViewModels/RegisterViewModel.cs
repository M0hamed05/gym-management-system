using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagementSystem.Domain.Enums;
namespace GymManagementSystem.Web.ViewModels;
public class RegisterViewModel
{
    [Required, StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;
    [DataType(DataType.Date)]
    public DateTime? BirthDate { get; set; }
    public Gender? Gender { get; set; }
    [StringLength(500)]
    public string? Address { get; set; }
    [Required]
    [Display(Name = "Choose your trainer")]
    public Guid? TrainerId { get; set; }
    [Required, DataType(DataType.Password)]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
    public List<SelectListItem> AvailableTrainers { get; set; } = new();
}
