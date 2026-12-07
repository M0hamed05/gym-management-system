using GymManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Web.Controllers;

[Authorize(Roles = "GymManager,Receptionist,Trainer,Member")]
public class ProductQnaController : Controller
{
    private readonly IProductQnaService _qna;
    private readonly IProductService _products;

    public ProductQnaController(IProductQnaService qna, IProductService products)
    {
        _qna = qna;
        _products = products;
    }

    [HttpGet]
    public async Task<IActionResult> Index(Guid? productId)
    {
        var canManage = User.IsInRole("GymManager") || User.IsInRole("Trainer");
        try
        {
            var items = await _qna.GetAllAsync(productId, includeInactive: canManage);
            var products = (await _products.GetAllAsync()).Where(p => p.IsActive || canManage).OrderBy(p => p.Name).ToList();
            ViewBag.Products = products;
            ViewBag.SelectedProductId = productId;
            ViewBag.CanManage = canManage;
            return View(items);
        }
        catch (Exception)
        {
            // Handles missing DB table/migration gracefully so the page doesn't crash.
            TempData["Error"] = "Product Q&A is not available right now. Please make sure the latest database migration has been applied.";
            ViewBag.Products = new List<GymManagementSystem.Application.DTOs.Products.ProductDto>();
            ViewBag.SelectedProductId = productId;
            ViewBag.CanManage = canManage;
            return View(new List<GymManagementSystem.Application.DTOs.Products.ProductQnaDto>());
        }
    }

    [Authorize(Roles = "GymManager,Trainer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid productId, string question, string answer)
    {
        try
        {
            var role = User.IsInRole("GymManager") ? "Admin" : "Trainer";
            await _qna.CreateAsync(productId, question, answer, User.Identity?.Name ?? role, role);
            TempData["Success"] = "Q&A added.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException || ex is InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception)
        {
            TempData["Error"] = "Could not save Q&A. Please make sure the latest database migration has been applied.";
        }
        return RedirectToAction(nameof(Index), new { productId });
    }

    [Authorize(Roles = "GymManager,Trainer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Guid productId, string question, string answer)
    {
        try
        {
            await _qna.UpdateAsync(id, question, answer);
            TempData["Success"] = "Q&A updated.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException || ex is InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception)
        {
            TempData["Error"] = "Could not update Q&A. Please make sure the latest database migration has been applied.";
        }
        return RedirectToAction(nameof(Index), new { productId });
    }

    [Authorize(Roles = "GymManager,Trainer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, Guid? productId)
    {
        try
        {
            await _qna.DeleteAsync(id);
            TempData["Success"] = "Q&A deleted.";
        }
        catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException || ex is InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception)
        {
            TempData["Error"] = "Could not delete Q&A. Please make sure the latest database migration has been applied.";
        }
        return RedirectToAction(nameof(Index), new { productId });
    }
}
