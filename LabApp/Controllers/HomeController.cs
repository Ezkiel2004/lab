using Microsoft.AspNetCore.Mvc;

namespace LabApp.Controllers;

/// <summary>
/// HomeController handles the root URL "/" via the default route.
/// Serves as the landing page of the application.
/// </summary>
public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewBag.PageTitle = "Welcome to LabApp";
        return View();
    }
}
