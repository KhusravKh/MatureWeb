using Microsoft.AspNetCore.Mvc;
using Northwind.EntityModels;
using Northwind.Mvc.Models;

namespace Northwind.Mvc.Controllers;

public class SuppliersController(NorthwindContext db) : Controller
{
    public IActionResult Index()
    {
        var model = new SuppliersIndexViewModel(db.Suppliers
            .OrderBy(c => c.Country)
            .ThenBy(c => c.CompanyName));

        return View(model);
    }

    public IActionResult Edit(int? id)
    {
        Supplier? supplierInDb = db.Suppliers.Find(id);
        SupplierViewModel model = new(
            supplierInDb is null ? 0 : 1, supplierInDb);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Supplier supplier)
    {
        int affected = 0;
        if (ModelState.IsValid)
        {
            Supplier? supplierInDb = db.Suppliers.Find(supplier.SupplierId);
            if (supplierInDb is not null)
            {
                supplierInDb.CompanyName = supplier.CompanyName;
                supplierInDb.Country = supplier.Country;
                supplierInDb.Phone = supplier.Phone;
                /*
                // Other properties not in the HTML form.
                supplierInDb.ContactName = supplier.ContactName;
                supplierInDb.ContactTitle = supplier.ContactTitle;
                supplierInDb.Address = supplier.Address;
                supplierInDb.City = supplier.City;
                supplierInDb.Region = supplier.Region;
                }
                supplierInDb.PostalCode = supplier.PostalCode;
                      supplierInDb.Fax = supplier.Fax;
                */
                affected = db.SaveChanges();
            }
        }

        SupplierViewModel model = new(
            affected, supplier);
        if (affected == 0)
        {
            return View(model);
        }

        return RedirectToAction("Index");
    }
    
    public IActionResult Delete(int? id)
    {
        Supplier? supplierInDb = db.Suppliers.Find(id);
        SupplierViewModel model = new(
            supplierInDb is null ? 0 : 1, supplierInDb);
        
        return View(model);
    }
    
    [HttpPost("/suppliers/delete/{id:int?}")]
    [ValidateAntiForgeryToken]
    public IActionResult DoTheDelete(int? id)
    {
        int affected = 0;
        Supplier? supplierInDb = db.Suppliers.Find(id);
        if (supplierInDb is not null)
        {
            db.Suppliers.Remove(supplierInDb);
            affected = db.SaveChanges();
        }
        SupplierViewModel model = new(
            affected, supplierInDb);
        
        if (affected == 0)
        {
            return View("Delete", model);
        }

        return RedirectToAction("Index");
    }


    public IActionResult Add()
    {
        SupplierViewModel model = new(
            0, new Supplier());

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(Supplier supplier)
    {
        int affected = 0;
        if (ModelState.IsValid)
        {
            db.Suppliers.Add(supplier);
            affected = db.SaveChanges();
        }

        SupplierViewModel model = new(
            affected, supplier);
        if (affected == 0)
        {
            return View(model);
        }

        return RedirectToAction("Index");
    }
}