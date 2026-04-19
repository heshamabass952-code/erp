using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using erp.Data;
using erp.Models;

using Microsoft.AspNetCore.Authorization;

namespace erp.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class SaleController : Controller
{
    private readonly ApplicationDbContext _context;

    public SaleController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var sales = _context.Sales.Include(s => s.Product).Include(s => s.Customer).ToList();
        return View(sales);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Products = _context.Products.ToList();
        ViewBag.Customers = _context.Customers.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Sale sale)
    {
        var product = _context.Products.Find(sale.ProductId);
        if (product != null && product.Stock >= sale.Quantity)
        {
            sale.TotalPrice = product.Price * sale.Quantity;
            product.Stock -= sale.Quantity;
            
            // Add Inventory Movement
            var movement = new InventoryMovement
            {
                ProductId = sale.ProductId,
                Quantity = sale.Quantity,
                Type = "Out",
                MovementDate = DateTime.Now
            };
            _context.InventoryMovements.Add(movement);

            _context.Sales.Add(sale);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        ModelState.AddModelError("", "الكمية المطلوبة غير متوفرة في المخزن");
        ViewBag.Products = _context.Products.ToList();
        ViewBag.Customers = _context.Customers.ToList();
        return View(sale);
    }
}
