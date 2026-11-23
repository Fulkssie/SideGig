using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>Editable account details shown on a student's profile page.</summary>
public class ProfileViewModel
{
    [Required, StringLength(80)]
    public string DisplayName { get; set; } = "";
    [EmailAddress]
    public string? Email { get; set; }
    public int? UniversityId { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}
