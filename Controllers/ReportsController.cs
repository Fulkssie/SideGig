using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers;

/// <summary>
/// Files community safety reports and gives moderators a review queue.
/// </summary>
public class ReportsController(SideGigContext db) : Controller
{
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int? gigId, string reason)
    {
        // validation for the report input
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500)
        {
            return BadRequest("Please enter a reason between 5 and 500 characters.");
        }

        if (gigId.HasValue && !await db.Gigs.AnyAsync(g => g.Id == gigId))
        {
            return NotFound("The specified gig does not exist.");
        }

        // creates a new report
        var report = new Report
        {
            GigId = gigId,
            Reason = reason.Trim(),
            ReporterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
        };

        db.Reports.Add(report);
        await db.SaveChangesAsync();

        // success handling
        TempData["Notice"] = "Your report was sent to the moderation team.";

        // Determine where to send the user back to
        string returnUrl = gigId.HasValue
            ? Url.Action(nameof(GigsController.Details), "Gigs", new { id = gigId })!
            : Url.Action(nameof(GigsController.Index), "Gigs")!;

        return Redirect(returnUrl);
    }

    [Authorize(Roles = "Moderator")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var reports = await db.Reports
            .Include(r => r.Gig)
            .Include(r => r.Reporter)
            .OrderBy(r => r.Status)
            .ThenByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(reports);
    }

    [Authorize(Roles = "Moderator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Marks a report as resolved
    /// </summary>
    public async Task<IActionResult> Resolve(int id)
    {
        var report = await db.Reports.FindAsync(id);
        if (report is null)
            return NotFound();

        report.Status = ReportStatus.Resolved;
        await db.SaveChangesAsync();

        TempData["Notice"] = "Report has been resolved.";
        return RedirectToAction(nameof(Index));
    }
}
