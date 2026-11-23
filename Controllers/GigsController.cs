using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers;

/// <summary>Browses and manages campus gigs and their bid workflow.</summary>
public class GigsController(SideGigContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, string? category)
    {
        // 1. Prepare the base query
        var query = db.Gigs
            .Include(g => g.Poster)
            .Where(g => g.Status == GigStatus.Open);

        // 2. Apply filters if they exist
        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(g => g.Title.Contains(q) || g.Description.Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(g => g.Category == category);
        }

        // 3. Prepare View Data
        ViewBag.Query = q;
        ViewBag.Category = category;
        ViewBag.Categories = await db.Gigs
            .Where(g => g.Status == GigStatus.Open)
            .Select(g => g.Category)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        var results = await query.OrderByDescending(g => g.PostedAt).ToListAsync();
        return View(results);
    }

    public async Task<IActionResult> Details(int id)
    {
        var gig = await db.Gigs
            .Include(g => g.Poster)
            .Include(g => g.AcceptedStudent)
            .Include(g => g.Bids)
                .ThenInclude(b => b.Student)
            .Include(g => g.Reviews)
                .ThenInclude(r => r.Author)
            .Include(g => g.Messages)
            .FirstOrDefaultAsync(g => g.Id == id);

        return gig is null ? NotFound() : View(gig);
    }

    [Authorize]
    [HttpGet]
    public IActionResult Create() => View(new GigFormViewModel());

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GigFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var gig = new Gig
        {
            Title = model.Title,
            Description = model.Description,
            Category = model.Category,
            Pay = model.Pay,
            Location = model.Location,
            Deadline = model.Deadline,
            PosterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
        };

        db.Gigs.Add(gig);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = gig.Id });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var gig = await db.Gigs.FindAsync(id);
        if (gig is null) return NotFound();
        if (gig.PosterId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();

        var model = new GigFormViewModel
        {
            Id = gig.Id,
            Title = gig.Title,
            Description = gig.Description,
            Category = gig.Category,
            Pay = gig.Pay,
            Location = gig.Location,
            Deadline = gig.Deadline
        };

        return View("Create", model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GigFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Create", model);

        var gig = await db.Gigs.FindAsync(id);
        if (gig is null) return NotFound();
        if (gig.PosterId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
        if (gig.Status != GigStatus.Open) return BadRequest("Only open gigs can be edited.");

        gig.Title = model.Title;
        gig.Description = model.Description;
        gig.Category = model.Category;
        gig.Pay = model.Pay;
        gig.Location = model.Location;
        gig.Deadline = model.Deadline;

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var gig = await db.Gigs.FindAsync(id);
        if (gig is null) return NotFound();
        if (gig.PosterId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();

        // Logic: Cannot delete if someone has already been accepted for the gig
        bool hasAcceptedParticipant = await db.Bids
            .AnyAsync(b => b.GigId == id && b.Status == BidStatus.Accepted);

        if (gig.Status != GigStatus.Open || hasAcceptedParticipant)
        {
            return BadRequest("This gig can no longer be removed.");
        }

        db.Gigs.Remove(gig);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var gig = await db.Gigs.FindAsync(id);
        if (gig is null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // Only the poster or the student can mark a gig as complete
        if (gig.PosterId != userId && gig.AcceptedStudentId != userId) 
            return Forbid();

        if (gig.Status != GigStatus.InProgress) 
            return BadRequest("Only in-progress gigs can be completed.");

        gig.Status = GigStatus.Completed;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
}
