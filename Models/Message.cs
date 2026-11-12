namespace SideGig.Models;

public class Message
{
    public int Id { get; set; }
    public int GigId { get; set; }
    public int SenderId { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime SentDate { get; set; }
    public bool IsRead { get; set; }

    public void MarkAsRead()
    {
        IsRead = true;
    }
}