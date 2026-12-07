using System.ComponentModel.DataAnnotations;
namespace GymManagementSystem.Web.ViewModels;
public class CreateStaffAccountViewModel
{
    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;
    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string JobTitle { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "999999999")]
    public decimal BaseSalary { get; set; }
    [Range(0, 10000)]
    public int MaxMembersCapacity { get; set; }
}
