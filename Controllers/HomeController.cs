using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LeagueManager.Models;

namespace LeagueManager.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    // GET: /Home/AboutGolf
    public IActionResult AboutGolf()
    {
        return View();
    }

    // GET: /Home/AboutMe
    public IActionResult AboutMe()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
