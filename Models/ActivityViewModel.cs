using System.Collections.Generic;

namespace SideGig1stRev.Models;

/// <summary>
/// A specialized ViewModel used to display a user's personal dashboard,
/// containing their own gig postings and all the bids they have placed.
/// </summary>
public class ActivityViewModel
{
    /// <summary>
    /// A list of all Gigs that the current user has created/posted.
    /// </summary>
    public List<Gig> PostedGigs { get; set; } = new List<Gig>();

    /// <summary>
    /// A list of all Bids placed by the current user on various gigs.
    /// </summary>
    public List<Bid> MyBids { get; set; } = new List<Bid>();
}
