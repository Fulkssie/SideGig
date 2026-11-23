using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Controllers.Api;

/// <summary>Provides review CRUD while enforcing completed-gig participation.</summary>
[ApiController]
[Route("api/gigs/{gigId:int}/reviews")]
public class ReviewsApiController(SideGigContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(int gigId)
    {
        if (!await db.Gigs.AnyAsync(g => g.Id == gigId)) return NotFound();

        var reviews = await db.Reviews
            .Where(r => r.GigId == gigId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new 
            { 
                r.Id, 
                r.Rating, 
                r.Comment, 
                r.CreatedAt, 
                r.AuthorId, 
                r.SubjectId 
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int gigId, int id)
    {
        var review = await db.Reviews
            .Where(r => r.GigId == gigId && r.Id == id)
            .Select(r => new { r.Id, r.Rating, r.Comment, r.CreatedAt, r.AuthorId, r.SubjectId })
            .FirstOrDefaultAsync();

        return review is null ? NotFound() : Ok(review);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(int gigId, [FromBody] ReviewFormViewModel input)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var gig = await db.Gigs.FindAsync(gigId);

        if (gig is null) return NotFound();

        // Only allow review if the gig is finished and the user was a participant
        var subjectId = userId == gig.PosterId ? gig.AcceptedStudentId : userId == gig.AcceptedStudentId ? gig.PosterId : null;
        
        if (gig.Status != GigStatus.Completed || subjectId is null) 
            return Forbid();

        // Prevent duplicate reviews for the same person on the same gig
        bool alreadyReviewed = await db.Reviews
            .AnyAsync(r => r.GigId == gigId && r.AuthorId == userId && r.SubjectId == subjectId);

        if (alreadyReviewed) 
            return Conflict("You have already reviewed this participant.");

        var review = new Review 
        { 
            GigId = gigId, 
            AuthorId = userId, 
            SubjectId = subjectId, 
            Rating = input.Rating, 
            Comment = input.Comment 
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync();

        return Created($"/api/gigs/{gigId}/reviews/{review.Id}", new { review.Id, review.Rating, review.Comment });
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int gigId, int id, [FromBody] ReviewFormViewModel input)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var review = await db.Reviews
            .FirstOrDefaultAsync(r => r.Id == id && r.GigId == gigId);

        if (review is null) return NotFound();

        // Security: Only the author can edit
        if (review.AuthorId != User.FindFirstValue(ClaimTypes.NameIdentifier)) 
            return Forbid();

        // Business Rule: 72-hour window to edit
        if (review.CreatedAt < DateTime.UtcNow.AddHours(-72)) 
            return Conflict("Reviews can be edited for 72 hours after posting.");

        review.Rating = input.Rating;
        review.Comment = input.Comment;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int gigId, int id)
    {
        var review = await db.Reviews
            .FirstOrDefaultAsync(r => r.Id == id && r.GigId == gigId);

        if (review is null) return NotFound();

        // Security: Only the author can delete
        if (review.AuthorId != User.FindFirstValue(ClaimTypes.NameIdentifier)) 
            return Forbid();

        db.Reviews.Remove(review);
        await db.SaveChangesAsync();
        
        return NoContent();
    }
}
