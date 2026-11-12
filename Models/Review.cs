namespace SideGig.Models;

public class Review
{
    public int Id { get; set; }
    public int? GigId { get; set; }
    public Gig? Gig { get; set; }
    public int ReviewerId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime DatePosted { get; set; }

    public void RecalculateRecipientRating()
    {
        Gig?.PostedBy?.RecalculateAggregateRating();
    }
}