namespace SideGig.Models;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UniversityEmail { get; set; } = string.Empty;
    public int UniversityId { get; set; }
    public University? University { get; set; }
    public string Major { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public string Bio { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public decimal AggregateRating { get; set; }
    public int CompletedGigCount { get; set; }
    public int WarningCount { get; set; }
    public bool IsModerator { get; set; }
    public bool IsBanned { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime LastActiveDate { get; set; }
    public List<Gig> PostedGigs { get; set; } = new();

    public void AddWarning()
    {
        WarningCount++;
    }

    public void Ban(string reason)
    {
        IsBanned = true;
    }

    public void Unban()
    {
        IsBanned = false;
    }

    public void RecalculateAggregateRating()
    {
        AggregateRating = 0;

        foreach (var gig in PostedGigs)
        {
            foreach (var review in gig.Reviews)
            {
                AggregateRating += review.Rating;
            }
        }
    }

    public void UpdateProfile(UserProfileDto profile)
    {
        FirstName = profile.FirstName;
        LastName = profile.LastName;
        Major = profile.Major;
        AcademicYear = profile.AcademicYear;
        Bio = profile.Bio;
        AvatarUrl = profile.AvatarUrl;
    }
}