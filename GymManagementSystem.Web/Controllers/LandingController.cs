using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymManagementSystem.Web.Controllers;
[AllowAnonymous]
[Route("/")]
public class LandingController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Member"))
                return RedirectToAction("Index", "MemberPortal");
            return RedirectToAction("Index", "Home");
        }
        return View();
    }
}
