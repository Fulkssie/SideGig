using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SideGig1stRev.Models;

/// <summary>
/// Represents the different stages of a bid in the gig workflow.
/// </summary>
public enum BidStatus
{
    Pending,
    Accepted,
    Rejected,
    Withdrawn
}

/// <summary>
/// Represents an offer made by a student for a specific gig.
/// This acts as the 'join' entity between a Student and a Gig.
/// </summary>
public class Bid
{
    // --- Primary Key ---
    public int Id { get; set; }
    
    [Required(ErrorMessage = "An offer amount is required.")]
    [Range(0.01, 10000.00, ErrorMessage = "Offer must be between $0.01 and $10,000.00.")]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Offer { get; set; }

    [StringLength(400, ErrorMessage = "Message cannot exceed 400 characters.")]
    public string? Message { get; set; }

    [Required]
    public BidStatus Status { get; set; } = BidStatus.Pending;

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    // --- Relationships
    [Required]
    public int GigId { get; set; }
    
    public Gig? Gig { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;

    public ApplicationUser? Student { get; set; }
}
