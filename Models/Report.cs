using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>
/// Represents the moderation workflow status of a safety report.
/// </summary>
public enum ReportStatus 
{ 
    Pending, 
    Reviewed, 
    Resolved 
}

/// <summary>
/// Represents a safety concern filed by a user regarding a specific Gig or another user.
/// </summary>
public class Report
{
    // --- Primary Key ---
    public int Id { get; set; }

    // --- Report Details ---

    [Required(ErrorMessage = "Please provide a reason for the report.")]
    [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters.")]
    [DataType(DataType.MultilineText)]
    public string Reason { get; set; } = string.Empty;

    public ReportStatus Status { get; set; } = ReportStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // --- Reporter (The person filing the report) ---

    [Required]
    public string ReporterId { get; set; } = string.Empty;
    
    public ApplicationUser? Reporter { get; set; }

    // --- Target of the Report (The "Subject") ---

    /// <summary>
    /// The ID of the Gig being reported (if the report is about a job posting).
    /// </summary>
    public int? GigId { get; set; }
    public Gig? Gig { get; set; }

    /// <summary>
    /// The ID of the User being reported (if the report is about a person).
    /// </summary>
    public string? ReportedUserId { get; set; }
    public ApplicationUser? ReportedUser { get; set; }
}
