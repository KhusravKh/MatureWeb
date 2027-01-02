using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    public IActionResult ProductDetail(int? id)
    {
        if (!id.HasValue)
        {
            return BadRequest("You must pass a product ID in the route, for example, /Home/ProductDetail/21");
        }

        Product? model = northwindContext.Products
            .Include(p => p.Category)
            .SingleOrDefault(p => p.ProductId == id);
        if (model is null)
        {
            return NotFound($"ProductId {id} not found.");
        }

        return View(model);
    }

    // This action method will handle GET and other requests except POST.
    [Authorize(Roles = "Administrators")] // Only authenticated users can access this action method.
    public IActionResult ModelBinding()
    {
        return View(); // The page with a form to submit.
    }

    [HttpPost] // This action method will handle POST requests.
    public IActionResult ModelBinding(Thing thing)
    {
        HomeModelBindingViewModel model = new(
            Thing: thing, HasErrors: !ModelState.IsValid,
            ValidationErrors: ModelState.Values
                .SelectMany(state => state.Errors)
                .Select(error => error.ErrorMessage)
        );
        return View(model); // Show the model bound thing.
    }

    public IActionResult ProductsThatCostMoreThan(decimal? price)
    {
        if (!price.HasValue)
        {
            return BadRequest(
                "You must pass a product price in the query string, for example, /Home/ProductsThatCostMoreThan?price=50");
        }

        IEnumerable<Product> model = northwindContext.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Where(p => p.UnitPrice > price);

        if (!model.Any())
        {
            return NotFound(
                $"No products cost more than {price:C}.");
        }

        // Format currency using web server's culture.
        ViewData["MaxPrice"] = price.Value.ToString("C", CultureInfo.InvariantCulture);
        // We can override the search path convention.
        return View("Views/Home/CostlyProducts.cshtml", model);
    }

    public IActionResult Orders(
        string? id = null, string? country = null)
    {
        // Start with a simplified initial model.
        IEnumerable<Order> model = northwindContext.Orders
            .Include(order => order.Customer)
            .Include(order => order.OrderDetails);
        // Add filtering based on parameters.
        if (id is not null)
        {
            model = model.Where(order => order.Customer?.CustomerId == id);
        }
        else if (country is not null)
        {
            model = model.Where(order => order.Customer?.Country == country);
        }

        model = model
            .OrderByDescending(order => order.OrderDetails
                .Sum(detail => detail.Quantity * detail.UnitPrice))
            .AsEnumerable();
        return View(model);
    }

    public IActionResult Shipper(Shipper shipper)
    {
        return View(shipper);
    }
    
    [Route("private")]
    public async Task<IActionResult> Privacy()
    {
        // Construct a dictionary to store properties of a shipper.
        Dictionary<string, string>? keyValuePairs = null;
        // Find the shipper with ID of 1.
        Shipper? shipper1 = await northwindContext.Shippers.FindAsync(1);
        if (shipper1 is not null)
        {
            keyValuePairs = new()
            {
                { "ShipperId", shipper1.ShipperId.ToString() },
                { "CompanyName", shipper1.CompanyName },
                { "Phone", shipper1.Phone ?? string.Empty }
            };
        }
        ViewData["shipper1"] = keyValuePairs;
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ProcessShipper(Shipper shipper)
    {
        return Json(shipper);
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}