using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Data;
using SideGig1stRev.Models;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Controllers.Api;

/// <summary>Creates student safety reports and provides the moderator review queue.</summary>
[ApiController]
[Route("api/reports")]
public class ReportsApiController(SideGigContext db) : ControllerBase
{
    /// <summary>
    /// Moderators only: List all reports.
    /// </summary>
    [Authorize(Roles = "Moderator")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reports = await db.Reports
            .Include(r => r.Gig)
            .OrderBy(r => r.Status)
            .ThenByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.Id,
                r.GigId,
                GigTitle = r.Gig == null ? "User report" : r.Gig.Title,
                r.ReportedUserId,
                r.ReporterId,
                r.Reason,
                Status = r.Status.ToString(),
                r.CreatedAt
            })
            .ToListAsync();

        return Ok(reports);
    }

    /// <summary>
    /// Anyone signed in can report a gig or a user.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReportInput input)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        // Ensure user is reporting something valid (either a Gig or a User)
        if (input.GigId is null && string.IsNullOrWhiteSpace(input.ReportedUserId))
            return BadRequest("You must report either a gig or a specific user.");

        if (input.GigId is not null && !await db.Gigs.AnyAsync(g => g.Id == input.GigId))
            return NotFound("The specified gig does not exist.");

        var report = new Report
        {
            GigId = input.GigId,
            ReportedUserId = input.ReportedUserId,
            Reason = input.Reason.Trim(),
            ReporterId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
        };

        db.Reports.Add(report);
        await db.SaveChangesAsync();

        return Created($"/api/reports/{report.Id}", new { report.Id, Status = report.Status.ToString() });
    }

    /// <summary>
    /// Moderators or the original reporter can view a specific report.
    /// </summary>
    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isModerator = User.IsInRole("Moderator");

        var report = await db.Reports
            .Where(r => r.Id == id && (isModerator || r.ReporterId == userId))
            .Select(r => new
            {
                r.Id,
                r.GigId,
                r.ReportedUserId,
                r.ReporterId,
                r.Reason,
                Status = r.Status.ToString(),
                r.CreatedAt
            })
            .FirstOrDefaultAsync();

        return report is null ? NotFound() : Ok(report);
    }

    /// <summary>
    /// Moderators only: Update report status (e.g., to Resolved or Reviewed).
    /// </summary>
    [Authorize(Roles = "Moderator")]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] ReportStatusInput input)
    {
        var report = await db.Reports.FindAsync(id);
        if (report is null) return NotFound();

        if (!Enum.TryParse<ReportStatus>(input.Status, true, out var status))
            return BadRequest("Invalid status. Use 'Pending', 'Reviewed', or 'Resolved'.");

        report.Status = status;
        await db.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// The reporter can delete their own pending report.
    /// </summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var report = await db.Reports.FindAsync(id);

        if (report is null) return NotFound();

        if (report.ReporterId != userId || report.Status != ReportStatus.Pending)
            return Forbid();

        db.Reports.Remove(report);
        await db.SaveChangesAsync();

        return NoContent();
    }
}

public class ReportInput
{
    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string Reason { get; set; } = "";
    public int? GigId { get; set; }
    public string? ReportedUserId { get; set; }
}

public class ReportStatusInput
{
    [Required]
    public string Status { get; set; } = "";
}
