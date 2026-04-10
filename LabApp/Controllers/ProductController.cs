using Microsoft.AspNetCore.Mvc;
using LabApp.Models;

namespace LabApp.Controllers;

/// <summary>
/// ProductController handles all requests routed through /products/{action}.
/// Demonstrates the Controller layer of the MVC pattern:
///   - Receives HTTP requests
///   - Prepares data (Model)
///   - Returns a View to render the response
/// </summary>
public class ProductController : Controller
{
    // Simulated in-memory product data (replaces a database for this lab)
    private static readonly List<Product> _products = new()
    {
        new() { Id=1, Name="Laptop Pro 15",    Category="Computers",    Price=52999.00m, Stock=12, Description="High-performance laptop for developers and creatives." },
        new() { Id=2, Name="Wireless Mouse",   Category="Peripherals",  Price=799.00m,   Stock=45, Description="Ergonomic wireless mouse with long battery life." },
        new() { Id=3, Name="USB-C Hub 7-in-1", Category="Accessories",  Price=1299.00m,  Stock=30, Description="Connects USB-C devices with 7 versatile ports." },
        new() { Id=4, Name="Mechanical KB",    Category="Peripherals",  Price=3499.00m,  Stock=8,  Description="Tactile mechanical keyboard with RGB backlight." },
        new() { Id=5, Name="Monitor 27\"",     Category="Displays",     Price=18999.00m, Stock=5,  Description="27-inch IPS display with 4K resolution and HDR." },
        new() { Id=6, Name="Webcam HD 1080p",  Category="Accessories",  Price=2199.00m,  Stock=22, Description="Full HD webcam with built-in noise-canceling mic." },
    };

    // -------------------------------------------------------
    // GET: /products/index  (mapped via custom route in Program.cs)
    // Passes a List<Product> as a strongly-typed model to the view
    // -------------------------------------------------------
    public IActionResult Index()
    {
        ViewBag.PageTitle   = "Product Catalog";
        ViewBag.TotalItems  = _products.Count;
        ViewBag.ActiveRoute = "/products/index";

        return View(_products);
    }

    // -------------------------------------------------------
    // GET: /products/details/{id}
    // Retrieves a single product by ID and passes it to the view
    // -------------------------------------------------------
    public IActionResult Details(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        ViewBag.PageTitle = $"Product Details — {product.Name}";
        return View(product);
    }

    // -------------------------------------------------------
    // GET: /products/about
    // Demonstrates a secondary custom-routed action
    // -------------------------------------------------------
    public IActionResult About()
    {
        ViewBag.PageTitle = "About This App";
        return View();
    }
}
