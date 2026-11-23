using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>
/// Extends the standard IdentityUser to add campus-specific information 
/// like Display Name and University affiliation.
/// </summary>
public class ApplicationUser : IdentityUser
{
    // --- Profile Information ---

    [StringLength(80, ErrorMessage = "Display Name cannot exceed 80 characters.")]
    [Display(Name = "Display Name")]
    public string? DisplayName { get; set; }

    // --- University Affiliation ---

    /// <summary>
    /// The university the student belongs to. 
    /// This is optional in case the user hasn't verified their school yet.
    /// </summary>
    public int? UniversityId { get; set; }
    
    public University? University { get; set; }

    // --- Activity Collections (Navigation Properties) ---

    /// <summary>
    /// A list of all Gigs that this user has posted.
    /// </summary>
    public virtual ICollection<Gig> PostedGigs { get; set; } = new List<Gig>();

    /// <summary>
    /// A list of all Bids placed by this user on various gigs.
    /// </summary>
    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
}
