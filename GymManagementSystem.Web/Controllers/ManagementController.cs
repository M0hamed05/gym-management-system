using GymManagementSystem.Application.DTOs.Products;
using GymManagementSystem.Application.DTOs.ProductCategories;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Web.Controllers;
[Authorize(Roles = "GymManager,Receptionist")]
public class ManagementController : Controller
{
    private readonly IProductService _products;
    private readonly IProductCategoryService _categories;
    private readonly IStockMovementService _stock;
    private readonly ApplicationDbContext _db;
    public ManagementController(
        IProductService products,
        IProductCategoryService categories,
        IStockMovementService stock, ApplicationDbContext db)
    {
        _products = products;
        _categories = categories;
        _stock = stock;
        _db = db;
    }
    public async Task<IActionResult> Products()
    {
        var model = new ProductsPageViewModel
        {
            Products = await _products.GetAllAsync(),
            Categories = await _categories.GetAllAsync()
        };
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        var model = new ProductFormViewModel
        {
            Categories = await _categories.GetAllAsync()
        };
        return View("ProductForm", model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _categories.GetAllAsync();
            return View("ProductForm", model);
        }
        try
        {
            await _products.CreateAsync(new CreateProductDto
            {
                Name = model.Name,
                Description = model.Description,
                Barcode = model.Barcode,
                CategoryId = model.CategoryId,
                PurchasePrice = model.PurchasePrice,
                SellingPrice = model.SellingPrice,
                CurrentStock = model.CurrentStock,
                MinimumStock = model.MinimumStock
            });
            TempData["Success"] = "Product created successfully.";
            return RedirectToAction(nameof(Products));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.Categories = await _categories.GetAllAsync();
            return View("ProductForm", model);
        }
    }
    [HttpGet]
    public async Task<IActionResult> EditProduct(Guid id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product == null)
            return NotFound();
        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Barcode = product.Barcode,
            CategoryId = product.CategoryId,
            PurchasePrice = product.PurchasePrice,
            SellingPrice = product.SellingPrice,
            CurrentStock = product.CurrentStock,
            MinimumStock = product.MinimumStock,
            IsActive = product.IsActive,
            Categories = await _categories.GetAllAsync()
        };
        return View("ProductForm", model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(ProductFormViewModel model)
    {
        if (model.Id == null)
            return BadRequest();
        if (!ModelState.IsValid)
        {
            model.Categories = await _categories.GetAllAsync();
            return View("ProductForm", model);
        }
        try
        {
            var result = await _products.UpdateAsync(model.Id.Value, new UpdateProductDto
            {
                Name = model.Name,
                Description = model.Description,
                Barcode = model.Barcode,
                CategoryId = model.CategoryId,
                PurchasePrice = model.PurchasePrice,
                SellingPrice = model.SellingPrice,
                MinimumStock = model.MinimumStock,
                IsActive = model.IsActive
            });
            if (!result)
                return NotFound();
            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Products));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.Categories = await _categories.GetAllAsync();
            return View("ProductForm", model);
        }
    }
    public async Task<IActionResult> Categories()
    {
        return View(new CategoriesPageViewModel
        {
            Categories = await _categories.GetAllAsync()
        });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please enter a valid category name.";
            return RedirectToAction(nameof(Categories));
        }
        try
        {
            await _categories.CreateAsync(new CreateProductCategoryDto
            {
                Name = model.Name,
                Description = model.Description
            });
            TempData["Success"] = "Category created successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Categories));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(CategoryFormViewModel model)
    {
        if (model.Id == null || !ModelState.IsValid)
            return RedirectToAction(nameof(Categories));
        try
        {
            var result = await _categories.UpdateAsync(model.Id.Value, new UpdateProductCategoryDto
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive
            });
            TempData[result ? "Success" : "Error"] =
                result ? "Category updated successfully." : "Category was not found.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Categories));
    }
    public async Task<IActionResult> Inventory()
    {
        return View(new InventoryPageViewModel
        {
            Inventory = await _stock.GetInventoryAsync(),
            LowStock = await _stock.GetLowStockAsync(),
            Movements = await _stock.GetAllAsync()
        });
    }

    [Authorize(Roles = "GymManager")]
    public async Task<IActionResult> Analytics(DateTime? from, DateTime? to, string sort = "best")
    {
        var query = _db.Sales.AsNoTracking().Include(x => x.Items).ThenInclude(x => x.Product)
            .Include(x => x.Member).AsQueryable();
        if (from.HasValue) query = query.Where(x => x.SaleDate >= from.Value.Date);
        if (to.HasValue) query = query.Where(x => x.SaleDate < to.Value.Date.AddDays(1));
        var sales = await query.OrderByDescending(x => x.SaleDate).ToListAsync();
        var rows = sales.SelectMany(s => s.Items.Select(i => new { Product = i.Product.Name, i.Quantity, Revenue = i.TotalPrice }))
            .GroupBy(x => x.Product).Select(g => new ProductSalesRow(g.Key, g.Sum(x => x.Quantity), g.Sum(x => x.Revenue)));
        rows = sort == "revenue" ? rows.OrderByDescending(x => x.Revenue) : sort == "least" ? rows.OrderBy(x => x.Quantity) : rows.OrderByDescending(x => x.Quantity);
        var members = sales.Where(x => x.MemberId.HasValue && x.Member != null).GroupBy(x => x.Member!)
            .Select(g => new MemberSalesRow(g.Key.FullName, g.Key.Phone, g.Count(), g.Sum(x => x.TotalAmount)))
            .OrderByDescending(x => x.Total);
        var model = new InventoryAnalyticsViewModel
        {
            From = from, To = to, Sort = sort, TotalSales = sales.Sum(x => x.TotalAmount), OrdersCount = sales.Count,
            UnitsSold = sales.SelectMany(x => x.Items).Sum(x => x.Quantity), Products = rows.ToList(),
            Members = members.ToList(),
            Orders = sales.Select(x => new OrderSalesRow(x.InvoiceNumber, x.SaleDate, x.Member?.FullName ?? "Walk-in", x.TotalAmount)).ToList(),
            LowStock = await _db.Products.AsNoTracking().Where(x => x.IsActive && x.CurrentStock <= x.MinimumStock)
                .OrderBy(x => x.CurrentStock).Select(x => new LowStockRow(x.Name, x.CurrentStock, x.MinimumStock)).ToListAsync()
        };
        return View(model);
    }

}

