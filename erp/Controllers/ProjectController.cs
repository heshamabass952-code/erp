using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using erp.Data;
using erp.Models;

namespace erp.Controllers;

[Authorize]
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var projects = _context.Projects.ToList();
        return View(projects);
    }
}
