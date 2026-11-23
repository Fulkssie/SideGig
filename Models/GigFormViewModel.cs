using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>Fields students can edit when posting a gig.</summary>
public class GigFormViewModel
{
    public int? Id { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = "";
    [Required, StringLength(1000), MinLength(10)]
    public string Description { get; set; } = "";
    [Required, StringLength(40)]
    public string Category { get; set; } = "Other";
    [Range(0, 10000)]
    public decimal Pay { get; set; }
    [Required, StringLength(100)]
    public string Location { get; set; } = "Campus";
    [DataType(DataType.Date)]
    public DateTime? Deadline { get; set; }
}

/// <summary>Fields accepted from the gig application form.</summary>
public class BidFormViewModel
{
    [Range(0, 10000)]
    public decimal Offer { get; set; }
    [StringLength(400)]
    public string? Message { get; set; }
}

/// <summary>Fields used to review a completed gig.</summary>
public class ReviewFormViewModel
{
    [Range(1, 5)]
    public int Rating { get; set; }
    [StringLength(500)]
    public string? Comment { get; set; }
}
