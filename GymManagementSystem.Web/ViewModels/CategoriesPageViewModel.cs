using GymManagementSystem.Application.DTOs.ProductCategories;
namespace GymManagementSystem.Web.ViewModels;
public class CategoriesPageViewModel
{
    public IReadOnlyList<ProductCategoryDto> Categories { get; set; } = [];
}
