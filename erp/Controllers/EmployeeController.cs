using Microsoft.AspNetCore.Mvc;
using erp.Models;

using erp.Data;

using Microsoft.AspNetCore.Authorization;

namespace erp.Controllers;

[Authorize(Roles = "Admin")]
public class EmployeeController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmployeeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var employees = _context.Employees.ToList();
        return View(employees);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Create(Employee employee)
    {
        if (ModelState.IsValid)
        {
            // Create the login account first
            if (!string.IsNullOrEmpty(employee.Username) && !string.IsNullOrEmpty(employee.Password))
            {
                var existingUser = _context.AppUsers.FirstOrDefault(u => u.Username == employee.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "اسم المستخدم موجود بالفعل");
                    return View(employee);
                }

                var user = new AppUser
                {
                    Username = employee.Username,
                    Password = employee.Password,
                    Role = employee.Role ?? "Worker"
                };
                _context.AppUsers.Add(user);
            }

            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(employee);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(Employee employee)
    {
        if (ModelState.IsValid)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(employee);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}
