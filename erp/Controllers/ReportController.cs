using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using erp.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace erp.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Customer")]
        public IActionResult CustomerReport()
        {
            var customerId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            
            ViewBag.MyOrders = _context.Sales
                .Where(s => s.CustomerId == customerId)
                .Include(s => s.Product)
                .OrderByDescending(s => s.SaleDate)
                .ToList();

            ViewBag.TotalSpent = _context.Sales
                .Where(s => s.CustomerId == customerId)
                .Sum(s => s.TotalPrice);

            return View();
        }

        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Index()
        {
            var now = DateTime.Now;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            ViewBag.TotalSalesMonth = _context.Sales
                .Where(s => s.SaleDate >= startOfMonth)
                .Sum(s => (decimal?)s.TotalPrice) ?? 0;

            ViewBag.TotalExpensesMonth = _context.Expenses
                .Where(e => e.Date >= startOfMonth)
                .Sum(e => (decimal?)e.Amount) ?? 0;

            ViewBag.TotalCustomers = _context.Customers.Count();
            ViewBag.TotalDeals = _context.Sales.Count();

            // Recent Sales
            ViewBag.RecentSales = _context.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.SaleDate)
                .Take(5)
                .ToList();

            // Recent Expenses
            ViewBag.RecentExpenses = _context.Expenses
                .OrderByDescending(e => e.Date)
                .Take(5)
                .ToList();

            // Stock alerts
            ViewBag.LowStockCount = _context.Products.Count(p => p.Stock < 10);
            ViewBag.LowStockProducts = _context.Products
                .Where(p => p.Stock < 10)
                .ToList();

            // Inventory Summary
            ViewBag.TotalInventoryValue = _context.Products.Sum(p => p.Price * p.Stock);

            // Detailed Data for Reports
            ViewBag.AllCustomers = _context.Customers.ToList();
            ViewBag.AllProducts = _context.Products.ToList();

            return View();
        }
    }
}
