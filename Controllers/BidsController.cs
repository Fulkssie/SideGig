using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers;

/// <summary>Handles browser form actions related to a gig's bids.</summary>
[Authorize]
public class BidsController(SideGigContext db) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int gigId, int bidId)
    {
        // 1. Find the gig and the bid in one go
        var gig = await db.Gigs.Include(g => g.Bids).FirstOrDefaultAsync(g => g.Id == gigId);
        var bid = await db.Bids.FirstOrDefaultAsync(b => b.Id == bidId && b.GigId == gigId);

        // 2. Validation checks
        if (gig is null || bid is null) return NotFound();
        
        if (gig.PosterId != User.FindFirstValue(ClaimTypes.NameIdentifier)) 
            return Forbid();

        if (gig.Status != GigStatus.Open || bid.Status != BidStatus.Pending) 
            return BadRequest("The gig or bid is no longer active.");

        // 3. Perform the business logic
        // Update the winning bid
        bid.Status = BidStatus.Accepted;
        
        // Update the gig status and link the student
        gig.AcceptedStudentId = bid.StudentId;
        gig.Status = GigStatus.InProgress;

        // Reject all other pending bids for this gig
        var otherBids = gig.Bids.Where(b => b.Id != bid.Id && b.Status == BidStatus.Pending);
        foreach (var other in otherBids)
        {
            other.Status = BidStatus.Rejected;
        }

        await db.SaveChangesAsync();

        TempData["Notice"] = "Student selected. The gig is now in progress.";
        return RedirectToAction("Details", "Gigs", new { id = gigId });
    }
}
