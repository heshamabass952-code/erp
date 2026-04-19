using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using erp.Data;
using erp.Models;
using Microsoft.AspNetCore.Authorization;

namespace erp.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class PurchaseController : Controller
{
    private readonly ApplicationDbContext _context;

    public PurchaseController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var purchases = _context.Purchases.Include(p => p.Product).Include(p => p.Supplier).ToList();
        return View(purchases);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Products = _context.Products.ToList();
        ViewBag.Suppliers = _context.Suppliers.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Purchase purchase)
    {
        if (ModelState.IsValid)
        {
            var product = _context.Products.Find(purchase.ProductId);
            if (product != null)
            {
                purchase.TotalPrice = purchase.UnitPrice * purchase.Quantity;
                product.Stock += purchase.Quantity;

                // Add Inventory Movement
                var movement = new InventoryMovement
                {
                    ProductId = purchase.ProductId,
                    Quantity = purchase.Quantity,
                    Type = "In",
                    MovementDate = DateTime.Now
                };
                _context.InventoryMovements.Add(movement);

                _context.Purchases.Add(purchase);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        ViewBag.Products = _context.Products.ToList();
        ViewBag.Suppliers = _context.Suppliers.ToList();
        return View(purchase);
    }
}
