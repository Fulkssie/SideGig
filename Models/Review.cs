using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>
/// Represents a performance rating and feedback left by a user regarding a completed gig.
/// </summary>
public class Review
{
    // --- Primary Key ---
    public int Id { get; set; }

    // --- Review Details ---

    [Required(ErrorMessage = "A rating is required.")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
    public int Rating { get; set; }

    [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
    [DataType(DataType.MultilineText)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // --- Relationships (Foreign Keys) ---

    [Required]
    public int GigId { get; set; }
    
    public Gig? Gig { get; set; }

    [Required]
    [Display(Name = "Reviewer")]
    public string AuthorId { get; set; } = string.Empty;
    
    public ApplicationUser? Author { get; set; }

    [Required]
    [Display(Name = "Recipient")]
    public string SubjectId { get; set; } = string.Empty;
    
    public ApplicationUser? Subject { get; set; }
}
