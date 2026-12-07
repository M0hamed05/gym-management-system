using GymManagementSystem.Application.DTOs.Products;
using GymManagementSystem.Application.DTOs.ProductCategories;
namespace GymManagementSystem.Web.ViewModels;
public class ProductFormViewModel
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Barcode { get; set; }
    public Guid CategoryId { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public bool IsActive { get; set; } = true;
    public IReadOnlyList<ProductCategoryDto> Categories { get; set; } = [];
}
