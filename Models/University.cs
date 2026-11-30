using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SideGig1stRev.Models;

/// <summary>
/// Represents a campus community that groups students and defines the 
/// email domain used for student verification.
/// </summary>
public class University
{
    // --- Primary Key ---
    public int Id { get; set; }
    
    // --- University Details ---

    [Required(ErrorMessage = "A university name is required.")]
    [StringLength(100, ErrorMessage = "University name cannot exceed 100 characters.")]
    [Display(Name = "University Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "The email domain is required (e.g., school.edu).")]
    [StringLength(120, ErrorMessage = "Email domain cannot exceed 120 characters.")]
    [Display(Name = "Email Domain")]
    public string EmailDomain { get; set; } = string.Empty;

    // --- Relationships ---

    /// <summary>
    /// Collection of all students registered under this university.
    /// </summary>
    public virtual ICollection<ApplicationUser> Students { get; set; } = new List<ApplicationUser>();
}
