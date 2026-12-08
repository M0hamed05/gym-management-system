using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Domain.Enums;
namespace GymManagementSystem.Web.ViewModels;
public class MemberFormViewModel
{
    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;
    [Required]
    [Phone]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;
    [Required, EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }
    [DataType(DataType.Date)]
    public DateTime? BirthDate { get; set; }
    [Required]
    public Gender Gender { get; set; } = Gender.Male;
    [StringLength(500)]
    public string? Address { get; set; }
    [StringLength(50)]
    public string? Barcode { get; set; } = string.Empty;
}



