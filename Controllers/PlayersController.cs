using LeagueManager.Data;
using LeagueManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Controllers;

public class PlayersController : Controller
{
    private readonly GolfContext _context;

    // GolfContext is injected by the DI container (registered in Program.cs)
    public PlayersController(GolfContext context)
    {
        _context = context;
    }

    // GET: /Players  or  /Players?teamId=2
    public async Task<IActionResult> Index(int? teamId)
    {
        var query = _context.Players.Include(p => p.Team).AsQueryable();
        if (teamId is not null)
        {
            query = query.Where(p => p.TeamId == teamId);
        }

        ViewBag.TeamFilter = await TeamListAsync(teamId);
        return View(await query.OrderBy(p => p.Handicap).ToListAsync());
    }

    // GET: /Players/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Teams = await TeamListAsync();
        return View(new Player());
    }

    // POST: /Players/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Player player)
    {
        await ValidateTeamAsync(player);
        if (!ModelState.IsValid)
        {
            ViewBag.Teams = await TeamListAsync(player.TeamId);
            return View(player);
        }
        _context.Players.Add(player);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Player '{player.FullName}' added.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Players/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player is null) return NotFound();
        ViewBag.Teams = await TeamListAsync(player.TeamId);
        return View(player);
    }

    // POST: /Players/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Player player)
    {
        if (id != player.Id) return BadRequest();
        await ValidateTeamAsync(player);
        if (!ModelState.IsValid)
        {
            ViewBag.Teams = await TeamListAsync(player.TeamId);
            return View(player);
        }

        var existing = await _context.Players.FindAsync(id);
        if (existing is null) return NotFound();
        existing.FirstName = player.FirstName;
        existing.LastName = player.LastName;
        existing.Handicap = player.Handicap;
        existing.TeamId = player.TeamId;
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Player '{player.FullName}' updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Players/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player is null) return NotFound();
        return View(player);
    }

    // POST: /Players/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player is null) return NotFound();
        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
        TempData["Message"] = "Player removed.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> TeamListAsync(int? selected = null)
    {
        var teams = await _context.Teams.OrderBy(t => t.Name).ToListAsync();
        return new SelectList(teams, nameof(Team.Id), nameof(Team.Name), selected);
    }

    private async Task ValidateTeamAsync(Player player)
    {
        if (!await _context.Teams.AnyAsync(t => t.Id == player.TeamId))
        {
            ModelState.AddModelError(nameof(Player.TeamId), "Please choose a valid team.");
        }
    }
}
