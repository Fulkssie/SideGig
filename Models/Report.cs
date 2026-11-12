namespace SideGig.Models;

public class Report
{
    public int Id { get; set; }
    public int ReportedById { get; set; }
    public int? ReportedUserId { get; set; }
    public int? ReportedGigId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ReportStatus Status { get; set; } = ReportStatus.Pending;
    public ResolutionAction? ResolutionAction { get; set; }
    public string? ModeratorNotes { get; set; }
    public DateTime DateFiled { get; set; }

    public void Resolve(ResolutionAction action, string notes)
    {
        Status = ReportStatus.Resolved;
        ResolutionAction = action;
        ModeratorNotes = notes;
    }

    public void Dismiss(string notes)
    {
        Status = ReportStatus.Dismissed;
        ModeratorNotes = notes;
    }
}