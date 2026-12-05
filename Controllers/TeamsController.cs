using LeagueManager.Data;
using LeagueManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Controllers;

public class TeamsController : Controller
{
    private readonly GolfContext _context;

    // GolfContext is injected by the DI container (registered in Program.cs)
    public TeamsController(GolfContext context)
    {
        _context = context;
    }

    // GET: /Teams
    public async Task<IActionResult> Index()
    {
        var teams = await _context.Teams.OrderBy(t => t.Name).ToListAsync();
        return View(teams);
    }

    // GET: /Teams/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var team = await _context.Teams
            .Include(t => t.Players.OrderBy(p => p.Handicap))
            .FirstOrDefaultAsync(t => t.Id == id);
        if (team is null) return NotFound();
        return View(team);
    }

    // GET: /Teams/Create
    public IActionResult Create()
    {
        return View(new Team());
    }

    // POST: /Teams/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Team team)
    {
        if (!ModelState.IsValid) return View(team);
        _context.Teams.Add(team);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Team '{team.Name}' created.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Teams/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team is null) return NotFound();
        return View(team);
    }

    // POST: /Teams/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Team team)
    {
        if (id != team.Id) return BadRequest();
        if (!ModelState.IsValid) return View(team);

        var existing = await _context.Teams.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Name = team.Name;
        existing.City = team.City;
        existing.Wins = team.Wins;
        existing.Losses = team.Losses;
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Team '{team.Name}' updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Teams/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team is null) return NotFound();
        return View(team);
    }

    // POST: /Teams/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team is null) return NotFound();
        _context.Teams.Remove(team); // players on the team are removed by cascade delete
        await _context.SaveChangesAsync();
        TempData["Message"] = "Team deleted.";
        return RedirectToAction(nameof(Index));
    }
}
