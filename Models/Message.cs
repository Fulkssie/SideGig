using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>
/// Represents a private message sent between participants of a specific Gig.
/// </summary>
public class Message
{
    // --- Primary Key ---
    public int Id { get; set; }

    // --- Message Content ---

    [Required(ErrorMessage = "You cannot send an empty message.")]
    [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Body { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    // --- Relationships (Foreign Keys) ---

    [Required]
    public int GigId { get; set; }
    
    public Gig? Gig { get; set; }

    [Required]
    public string SenderId { get; set; } = string.Empty;
    
    public ApplicationUser? Sender { get; set; }

    [Required]
    public string RecipientId { get; set; } = string.Empty;
    
    public ApplicationUser? Recipient { get; set; }
}
