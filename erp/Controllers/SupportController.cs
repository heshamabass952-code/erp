using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using erp.Data;
using erp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace erp.Controllers;

[Authorize]
public class SupportController : Controller
{
    private readonly ApplicationDbContext _context;

    public SupportController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Customer")]
    public IActionResult MyTickets()
    {
        var customerId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
        var tickets = _context.Tickets.Where(t => t.CustomerId == customerId).ToList();
        return View(tickets);
    }

    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Index()
    {
        var tickets = _context.Tickets.Include(t => t.Customer).ToList();
        return View(tickets);
    }

    [Authorize]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Ticket ticket)
    {
        if (ModelState.IsValid)
        {
            if (User.FindFirst("UserType")?.Value == "Customer")
            {
                ticket.CustomerId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            }
            
            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            if (User.FindFirst("UserType")?.Value == "Customer")
                return RedirectToAction(nameof(MyTickets));
            else
                return RedirectToAction(nameof(Index));
        }
        return View(ticket);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var ticket = _context.Tickets.Find(id);
        if (ticket != null)
        {
            _context.Tickets.Remove(ticket);
            _context.SaveChanges();
        }

        if (User.FindFirst("UserType")?.Value == "Customer")
            return RedirectToAction(nameof(MyTickets));
        else
            return RedirectToAction(nameof(Index));
    }
}
