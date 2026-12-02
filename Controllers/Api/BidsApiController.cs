using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers.Api;

/// <summary>
/// API Controller for managing bids on gigs. 
/// Handles student submissions and poster acceptances.
/// </summary>
[ApiController]
[Route("api/gigs/{gigId:int}/bids")]
[Authorize] // All actions in this controller require the user to be signed in
public class BidsApiController(SideGigContext db) : ControllerBase
{
    /// <summary>
    /// Allows a student to place a bid on an open gig.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(int gigId, [FromBody] BidFormViewModel input)
    {
        //Validation
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        //Identity checks
        var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(studentId))
            return Unauthorized();

        var gig = await db.Gigs.FindAsync(gigId);

        if (gig is null)
            return NotFound(new { message = "Gig not found." });

        if (gig.Status != GigStatus.Open)
            return Conflict(new { message = "This gig is no longer accepting bids." });

        if (gig.PosterId == studentId)
            return Conflict(new { message = "You cannot bid on your own gig." });

        bool alreadyBidded = await db.Bids.AnyAsync(b => b.GigId == gigId && b.StudentId == studentId);
        if (alreadyBidded)
            return Conflict(new { message = "You have already submitted a bid for this gig." });

        //Create and save the bid
        var bid = new Bid
        {
            GigId = gigId,
            StudentId = studentId,
            Offer = input.Offer,
            Message = input.Message
        };

        db.Bids.Add(bid);
        await db.SaveChangesAsync();

        string statusString = bid.Status.ToString();

        return Created($"/api/gigs/{gigId}/bids/{bid.Id}", new
        {
            bid.Id,
            bid.Offer,
            Status = statusString
        });
    }

    /// <summary>
    /// Allows the gig poster to accept a specific bid, closing the gig for others.
    /// </summary>
    [HttpPut("{bidId:int}/accept")]
    public async Task<IActionResult> Accept(int gigId, int bidId)
    {
        var posterId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(posterId))
            return Unauthorized();

        var gig = await db.Gigs
            .Include(g => g.Bids)
            .FirstOrDefaultAsync(g => g.Id == gigId);

        if (gig is null)
            return NotFound(new { message = "Gig not found." });

        if (gig.PosterId != posterId)
            return Forbid();

        var bid = gig.Bids.FirstOrDefault(b => b.Id == bidId);

        if (bid is null)
            return NotFound(new { message = "Bid not found." });

        if (gig.Status != GigStatus.Open || bid.Status != BidStatus.Pending)
            return Conflict(new { message = "The gig or bid is no longer available for selection." });

        bid.Status = BidStatus.Accepted;
        gig.AcceptedStudentId = bid.StudentId;
        gig.Status = GigStatus.InProgress;

        // Reject all other pending bids to close the gig
        var otherPendingBids = gig.Bids.Where(b => b.Id != bid.Id && b.Status == BidStatus.Pending);
        foreach (var other in otherPendingBids)
        {
            other.Status = BidStatus.Rejected;
        }

        await db.SaveChangesAsync();

        return Ok(new { message = "Student selected. The gig is now in progress." });
    }
}
