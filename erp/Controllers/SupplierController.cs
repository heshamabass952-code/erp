using Microsoft.AspNetCore.Mvc;
using erp.Data;
using erp.Models;
using Microsoft.AspNetCore.Authorization;

namespace erp.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class SupplierController : Controller
{
    private readonly ApplicationDbContext _context;

    public SupplierController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var suppliers = _context.Suppliers.ToList();
        return View(suppliers);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Supplier supplier)
    {
        if (ModelState.IsValid)
        {
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(supplier);
    }
}
