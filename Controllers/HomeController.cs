using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;

namespace SideGig1stRev.Controllers;

public class HomeController(SideGigContext db) : Controller
{
    /// <summary>
    /// Shows the 6 most recent open campus gigs on the landing page.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var latestGigs = await db.Gigs
            .Include(g => g.Poster)
            .Where(g => g.Status == GigStatus.Open)
            .OrderByDescending(g => g.PostedAt)
            .Take(6)
            .ToListAsync();

        return View(latestGigs);
    }

    [HttpGet]
    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    /// <summary>
    /// Shows the error page with the request ID for debugging.
    /// </summary>
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
