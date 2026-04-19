using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using erp.Data;
using erp.Models;

using Microsoft.AspNetCore.Authorization;

namespace erp.Controllers;

[Authorize(Roles = "Admin,Manager,Worker")]
public class InventoryController : Controller
{
    private readonly ApplicationDbContext _context;

    public InventoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.StockLevels = _context.Products.ToList();
        var movements = _context.InventoryMovements.Include(m => m.Product).ToList();
        return View(movements);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Products = _context.Products.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(InventoryMovement movement)
    {
        var product = _context.Products.Find(movement.ProductId);
        if (product != null)
        {
            if (movement.Type == "In")
            {
                product.Stock += movement.Quantity;
            }
            else if (movement.Type == "Out" && product.Stock >= movement.Quantity)
            {
                product.Stock -= movement.Quantity;
            }
            else
            {
                ModelState.AddModelError("", "لا توجد كمية كافية للإخراج");
                ViewBag.Products = _context.Products.ToList();
                return View(movement);
            }
            
            _context.InventoryMovements.Add(movement);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Products = _context.Products.ToList();
        return View(movement);
    }
}
