namespace SideGig.Models;

public class Bid
{
    public int Id { get; set; }
    public int GigId { get; set; }
    public int UserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public BidStatus Status { get; set; } = BidStatus.Pending;
    public DateTime SubmittedDate { get; set; }

    public void Accept() => Status = BidStatus.Accepted;
    public void Reject() => Status = BidStatus.Rejected;
    public void Withdraw() => Status = BidStatus.Withdrawn;
}