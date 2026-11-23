using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers;

/// <summary>Shows the gigs and bids connected to the signed-in student.</summary>
[Authorize]
public class ActivityController(SideGigContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Fetch Posted Gigs
        var postedGigs = await db.Gigs
            .Where(g => g.PosterId == userId)
            .OrderByDescending(g => g.PostedAt)
            .ToListAsync();

        // Fetch My Bids (including necessary Gig info)
        var myBids = await db.Bids
            .Include(b => b.Gig)
            .Where(b => b.StudentId == userId)
            .OrderByDescending(b => b.SubmittedAt)
            .ToListAsync();

        var model = new ActivityViewModel
        {
            PostedGigs = postedGigs,
            MyBids = myBids
        };

        return View(model);
    }
}
