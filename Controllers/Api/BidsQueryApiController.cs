using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Controllers.Api;

/// <summary>
/// Reads, updates, and withdraws bids. 
/// Handles students withdrawing bids and posters managing their bids.
/// </summary>
[ApiController]
[Route("api/bids")]
[Authorize] // All API actions require authentication
public class BidsQueryApiController(SideGigContext db) : ControllerBase
{
    /// <summary>
    /// Returns all bids related to the user (as a student or as a poster).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // We project into an anonymous object so we don't accidentally 
        // expose sensitive data or cause circular reference errors during JSON serialization.
        var bids = await db.Bids
            .Where(b => b.StudentId == userId || b.Gig!.PosterId == userId)
            .Select(b => new 
            { 
                b.Id, 
                b.GigId, 
                GigTitle = b.Gig!.Title, 
                b.StudentId, 
                b.Offer, 
                b.Message, 
                Status = b.Status.ToString(), 
                b.SubmittedAt 
            })
            .OrderByDescending(b => b.SubmittedAt)
            .ToListAsync();

        return Ok(bids);
    }

    /// <summary>
    /// Gets details for a specific bid.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        var bid = await db.Bids
            .Include(b => b.Gig)
            .Where(b => b.Id == id && (b.StudentId == userId || b.Gig!.PosterId == userId))
            .Select(b => new 
            { 
                b.Id, 
                b.GigId, 
                GigTitle = b.Gig!.Title, 
                b.StudentId, 
                b.Offer, 
                b.Message, 
                Status = b.Status.ToString(), 
                b.SubmittedAt 
            })
            .FirstOrDefaultAsync();

        return bid is null ? NotFound() : Ok(bid);
    }

    /// <summary>
    /// Updates the status of a bid (e.g., Student withdraws, or Poster changes status).
    /// </summary>
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] BidStatusInput input)
    {
        // 1. Validate the input status
        if (!Enum.TryParse<BidStatus>(input.Status, true, out var newStatus))
            return BadRequest("Invalid status provided.");

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // We need to include the Gig because the status change might affect the Gig (e.g., Accept)
        var bid = await db.Bids
            .Include(b => b.Gig)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bid is null || bid.Gig is null) 
            return NotFound();

        // 2. Handle Student Withdrawal
        if (newStatus == BidStatus.Withdrawn)
        {
            // Only the student who made the bid can withdraw it, and only if it's still pending
            if (bid.StudentId != userId || bid.Status != BidStatus.Pending) 
                return Forbid();

            bid.Status = BidStatus.Withdrawn;
        }
        // 3. Handle Poster Actions (Accept/Reject)
        else
        {
            // Only the Gig Poster can change the status of a bid they received
            if (bid.Gig.PosterId != userId) 
                return Forbid();

            if (bid.Status != BidStatus.Pending) 
                return Conflict("Cannot change status of a completed or withdrawn bid.");

            // If the poster is accepting this bid
            if (newStatus == BidStatus.Accepted)
            {
                if (bid.Gig.Status != GigStatus.Open)
                    return Conflict("This gig is no longer open for new selections.");

                bid.Status = BidStatus.Accepted;
                bid.Gig.AcceptedStudentId = bid.StudentId;
                bid.Gig.Status = GigStatus.InProgress;

                // Automatically reject all other pending bids for this gig
                var otherBids = await db.Bids
                    .Where(b => b.GigId == bid.GigId && b.Id != id && b.Status == BidStatus.Pending)
                    .ToListAsync();

                foreach (var other in otherBids)
                {
                    other.Status = BidStatus.Rejected;
                }
            }
            // If the poster is manually rejecting a bid
            else if (newStatus == BidStatus.Rejected)
            {
                bid.Status = BidStatus.Rejected;
            }
            else
            {
                return BadRequest("Invalid status transition.");
            }
        }

        await db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Deletes a bid (Only allowed for pending bids by the student).
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var bid = await db.Bids.FirstOrDefaultAsync(b => b.Id == id);

        if (bid is null) 
            return NotFound();

        // Security: Only the student can delete their own pending bid
        if (bid.StudentId != userId || bid.Status != BidStatus.Pending) 
            return Forbid();

        db.Bids.Remove(bid);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

public class BidStatusInput
{
    [Required]
    public string Status { get; set; } = "";
}
