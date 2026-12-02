using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>
/// Extends the standard IdentityUser to add campus specific information 
/// </summary>
public class ApplicationUser : IdentityUser
{

    [StringLength(80, ErrorMessage = "Display Name cannot exceed 80 characters.")]
    [Display(Name = "Display Name")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// The university the student belongs to. 
    /// optional checks! ^^
    /// </summary>
    public int? UniversityId { get; set; }

    public University? University { get; set; }

    /// <summary>
    /// A list of all gigs that this user has posted.
    /// </summary>
    public virtual ICollection<Gig> PostedGigs { get; set; } = new List<Gig>();

    /// <summary>
    /// A list of all Bids placed by this user on various gigs.
    /// </summary>
    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
}
