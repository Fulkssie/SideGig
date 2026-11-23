using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;

namespace SideGig1stRev.Controllers;

/// <summary>Allows participants to review each other after a completed gig.</summary>
[Authorize]
public class ReviewsController(SideGigContext db) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int gigId, ReviewFormViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var gig = await db.Gigs.FindAsync(gigId);

        // 1. Basic Validation
        if (gig is null) return NotFound();
        if (!ModelState.IsValid) return RedirectToAction("Details", "Gigs", new { id = gigId });

        // 2. Logic: Identify the "Subject" as a STRING (to match the Model)
        string? subjectId = null;

        if (userId == gig.PosterId)
        {
            // If I am the Poster, the subject is the student's ID (as a string)
            subjectId = gig.AcceptedStudentId?.ToString();
        }
        else if (userId == gig.AcceptedStudentId)
        {
            // If I am the Student, the subject is the poster's ID (as a string)
            subjectId = gig.PosterId?.ToString();
        }

        // 3. Business Rule Enforcement
        if (gig.Status != GigStatus.Completed || string.IsNullOrEmpty(subjectId))
        {
            return Forbid();
        }

        // 4. Prevent Duplicate Reviews
        bool alreadyReviewed = await db.Reviews.AnyAsync(r => 
            r.GigId == gigId && 
            r.AuthorId == userId && 
            r.SubjectId == subjectId);

        if (alreadyReviewed)
        {
            return Conflict("You have already reviewed this participant.");
        }

        // 5. Database Operations
        var review = new Review
        {
            GigId = gigId,
            AuthorId = userId,
            SubjectId = subjectId!,
            Rating = model.Rating,
            Comment = model.Comment
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync();

        TempData["Notice"] = "Review submitted successfully!";
        return RedirectToAction("Details", "Gigs", new { id = gigId });
    }
}
