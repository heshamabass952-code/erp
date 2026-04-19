using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using erp.Data;
using erp.Models;

namespace erp.Controllers;

[Authorize]
public class FinanceController : Controller
{
    private readonly ApplicationDbContext _context;

    public FinanceController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var expenses = _context.Expenses.ToList();
        return View(expenses);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Expense expense)
    {
        if (ModelState.IsValid)
        {
            _context.Expenses.Add(expense);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        return View(expense);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var expense = _context.Expenses.Find(id);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}
