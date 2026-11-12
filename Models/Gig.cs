namespace SideGig.Models;

public class Gig
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Fee { get; set; }
    public string Category { get; set; } = string.Empty;
    public GigStatus Status { get; set; } = GigStatus.Open;
    public DateTime Deadline { get; set; }
    public string LocationOrFormat { get; set; } = string.Empty;
    public int PostedById { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public bool IsSoftDeleted { get; set; }
    public DateTime? SoftDeletedAt { get; set; }
    public DateTime? InProgressDate { get; set; }
    public List<Review> Reviews { get; set; } = new();
    public User? PostedBy { get; set; }

    public void Cancel()
    {
        Status = GigStatus.Cancelled;
    }

    public void TransitionToInProgress()
    {
        Status = GigStatus.InProgress;
        InProgressDate = DateTime.Now;
    }

    public void TransitionToCompleted()
    {
        Status = GigStatus.Completed;
        CompletedDate = DateTime.Now;
    }

    public void SoftDelete()
    {
        IsSoftDeleted = true;
        SoftDeletedAt = DateTime.Now;
    }
}