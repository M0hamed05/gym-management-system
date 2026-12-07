using System.ComponentModel.DataAnnotations;
namespace GymManagementSystem.Web.ViewModels;
public class EditStaffViewModel
{
    public Guid Id { get; set; }
    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, Phone, StringLength(20)] public string Phone { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "999999999")] public decimal BaseSalary { get; set; }
    [Range(0, 10000)] public int MaxMembersCapacity { get; set; }
}
