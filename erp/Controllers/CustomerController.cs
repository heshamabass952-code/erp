using Microsoft.AspNetCore.Mvc;
using erp.Data;
using erp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using erp.Services;
using System;
using System.Threading.Tasks;

namespace erp.Controllers;

[Authorize]
public class CustomerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public CustomerController(ApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [Authorize(Roles = "Customer")]
    public IActionResult Dashboard()
    {
        var customerId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
        
        ViewBag.RecentOrders = _context.Sales
            .Where(s => s.CustomerId == customerId)
            .Include(s => s.Product)
            .OrderByDescending(s => s.SaleDate)
            .Take(5)
            .ToList();

        ViewBag.OpenTickets = _context.Tickets
            .Where(t => t.CustomerId == customerId && t.Status != "Closed")
            .Count();

        ViewBag.TotalSpent = _context.Sales
            .Where(s => s.CustomerId == customerId)
            .Sum(s => s.TotalPrice);

        return View();
    }

    [Authorize(Roles = "Customer")]
    public IActionResult MyOrders()
    {
        var customerId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
        var orders = _context.Sales
            .Where(s => s.CustomerId == customerId)
            .Include(s => s.Product)
            .OrderByDescending(s => s.SaleDate)
            .ToList();
        return View(orders);
    }

    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Index()
    {
        var customers = _context.Customers.ToList();
        return View(customers);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<IActionResult> Create(Customer customer)
    {
        if (ModelState.IsValid)
        {
            // Check if email already exists
            var existingCustomer = _context.Customers.FirstOrDefault(c => c.Email == customer.Email);
            if (existingCustomer != null)
            {
                ModelState.AddModelError("Email", "هذا البريد الإلكتروني مسجل بالفعل لعميل آخر.");
                TempData["ErrorMessage"] = "حدث خطأ: البريد الإلكتروني مسجل مسبقاً.";
                return View(customer);
            }

            customer.VerificationToken = null;
            customer.IsEmailVerified = true;
            customer.EnabledServices = "All"; // Activate all services by default
            
            _context.Customers.Add(customer);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "تم إنشاء ملف العميل بنجاح!";

            return RedirectToAction("Index");
        }
        
        TempData["ErrorMessage"] = "يرجى التحقق من صحة البيانات المدخلة.";
        return View(customer);
    }

    [Authorize(Roles = "Customer")]
    [HttpGet]
    public IActionResult PlaceOrder(int productId)
    {
        var product = _context.Products.Find(productId);
        if (product == null) return NotFound();

        var sale = new Sale
        {
            ProductId = productId,
            Product = product,
            SaleDate = DateTime.Now,
            Quantity = 1
        };

        return View(sale);
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PlaceOrder(Sale sale)
    {
        var customerId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
        var product = _context.Products.Find(sale.ProductId);

        if (product == null) return NotFound();

        if (sale.Quantity > product.Stock)
        {
            ModelState.AddModelError("Quantity", "الكمية المطلوبة غير متوفرة في المخزن حالياً.");
            sale.Product = product;
            return View(sale);
        }

        sale.CustomerId = customerId;
        sale.TotalPrice = (product.Price * sale.Quantity);
        sale.SaleDate = DateTime.Now;

        // Add Sale
        _context.Sales.Add(sale);

        // Update Stock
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

        _context.SaveChanges();

        TempData["SuccessMessage"] = "تم إرسال طلبك بنجاح! يمكنك متابعة حالة الطلب من سجل المشتريات.";
        return RedirectToAction("MyOrders");
    }

    [AllowAnonymous]
    public IActionResult VerifyEmail(string token)
    {
        if (string.IsNullOrEmpty(token)) return View();

        var customer = _context.Customers.FirstOrDefault(c => c.VerificationToken == token);
        if (customer != null)
        {
            customer.IsEmailVerified = true;
            customer.VerificationToken = null;
            customer.VerificationCode = null;
            _context.SaveChanges();
            ViewBag.Message = "تم تفعيل بريدك الإلكتروني بنجاح!";
        }
        else
        {
            ViewBag.Error = "رابط التفعيل غير صالح أو منتهي الصلاحية.";
        }
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public IActionResult VerifyCode(string code)
    {
        if (string.IsNullOrEmpty(code))
        {
            ViewBag.Error = "يرجى إدخال رمز التأكيد.";
            return View("VerifyEmail");
        }

        var customer = _context.Customers.FirstOrDefault(c => c.VerificationCode == code);
        if (customer != null)
        {
            customer.IsEmailVerified = true;
            customer.VerificationToken = null;
            customer.VerificationCode = null;
            _context.SaveChanges();
            ViewBag.Message = "تم تفعيل بريدك الإلكتروني بنجاح!";
        }
        else
        {
            ViewBag.Error = "رمز التأكيد غير صحيح أو منتهي الصلاحية.";
        }
        return View("VerifyEmail");
    }

    [HttpGet]
    public IActionResult CustomizeServices(int id)
    {
        var customer = _context.Customers.Find(id);
        if (customer == null) return NotFound();
        return View(customer);
    }

    [HttpPost]
    public IActionResult CustomizeServices(int id, string[] selectedServices)
    {
        var customer = _context.Customers.Find(id);
        if (customer != null)
        {
            customer.EnabledServices = string.Join(",", selectedServices);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(customer);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Edit(int id)
    {
        var customer = _context.Customers.Find(id);
        if (customer == null) return NotFound();
        return View(customer);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Edit(Customer customer)
    {
        if (ModelState.IsValid)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(customer);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var customer = _context.Customers.Find(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}
