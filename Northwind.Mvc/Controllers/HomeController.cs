using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Northwind.EntityModels;
using Northwind.Mvc.Models;

namespace Northwind.Mvc.Controllers;

public class HomeController(
    ILogger<HomeController> logger,
    NorthwindContext northwindContext) : Controller
{
    public IActionResult Index()
    {
        logger.LogInformation("HomeController.Index() called");
        var model = new HomeIndexViewModel(
            VisitorsCount: Random.Shared.Next(1, 1000),
            Categories: northwindContext.Categories.ToList(),
            Products: northwindContext.Products.ToList());
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}