using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SideGig1stRev.Models;

/// <summary>
/// Represents the lifecycle stage of a Gig.
/// </summary>
public enum GigStatus 
{ 
    Open, 
    InProgress, 
    Completed, 
    Cancelled 
}

/// <summary>
/// Represents a job posting created by a student on campus.
/// </summary>
public class Gig
{
    // --- Primary Key ---
    public int Id { get; set; }

    // --- Core Details ---
    
    [Required(ErrorMessage = "A title is required.")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "A description is required.")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a category.")]
    [StringLength(40, ErrorMessage = "Category name is too long.")]
    public string Category { get; set; } = "Other";

    [Required]
    [Range(0.01, 10000.00, ErrorMessage = "Pay must be between $0.01 and $10,000.00.")]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Pay { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
    public string Location { get; set; } = "Campus";

    [DataType(DataType.Date)]
    public DateTime? Deadline { get; set; }

    // --- Status and Timing ---

    public GigStatus Status { get; set; } = GigStatus.Open;
    public DateTime PostedAt { get; set; } = DateTime.UtcNow;

    // --- Ownership & Participants ---

    [Required]
    public string PosterId { get; set; } = string.Empty;
    
    public ApplicationUser? Poster { get; set; }

    public string? AcceptedStudentId { get; set; }
    
    public ApplicationUser? AcceptedStudent { get; set; }

    // --- Navigation Properties (Relationships) ---

    /// <summary>
    /// Collection of all offers submitted for this gig.
    /// </summary>
    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

    /// <summary>
    /// Reviews left by students after the gig is completed.
    /// </summary>
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    /// <summary>
    /// Communication history between the poster and the accepted student.
    /// </summary>
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
