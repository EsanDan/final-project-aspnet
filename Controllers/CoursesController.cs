using LeagueManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Controllers;

public class CoursesController : Controller
{
    private readonly GolfContext _context;

    // GolfContext is injected by the DI container (registered in Program.cs)
    public CoursesController(GolfContext context)
    {
        _context = context;
    }

    // GET: /Courses
    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses.OrderBy(c => c.Name).ToListAsync();
        return View(courses);
    }
}
