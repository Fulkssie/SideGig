namespace SideGig.Models;

public class University
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string EmailSuffix { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}