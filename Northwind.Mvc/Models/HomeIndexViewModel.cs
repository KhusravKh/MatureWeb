using Northwind.EntityModels;

namespace Northwind.Mvc.Models;

public record HomeIndexViewModel(int VisitorsCount, IList<Category> Categories, IList<Product> Products);