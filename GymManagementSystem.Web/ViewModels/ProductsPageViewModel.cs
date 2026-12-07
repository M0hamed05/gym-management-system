using GymManagementSystem.Application.DTOs.Products;
using GymManagementSystem.Application.DTOs.ProductCategories;
namespace GymManagementSystem.Web.ViewModels;
public class ProductsPageViewModel
{
    public IReadOnlyList<ProductDto> Products { get; set; } = [];
    public IReadOnlyList<ProductCategoryDto> Categories { get; set; } = [];
}
