using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SideGig1stRev.Models;

namespace SideGig1stRev.Data;

/// <summary>
/// The core database context for SideGig. 
/// Manages the mapping between C# objects and the database tables.
/// </summary>
public class SideGigContext : IdentityDbContext<ApplicationUser>
{
    public SideGigContext(DbContextOptions<SideGigContext> options)
        : base(options)
    {
    }

    // --- Tables (DbSets) ---
    public DbSet<University> Universities { get; set; } = null!;
    public DbSet<Gig> Gigs { get; set; } = null!;
    public DbSet<Bid> Bids { get; set; } = null!;
    public DbSet<Review> Reviews { get; set; } = null!;
    public DbSet<Message> Messages { get; set; } = null!;
    public DbSet<Report> Reports { get; set; } = null!;

    /// <summary>
    /// Configures the database schema, constraints, and relationships.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Always call base first to ensure Identity (Users/Roles) tables are created correctly
        base.OnModelCreating(builder);

        // --- 1. Uniqueness Constraints ---
        // Prevents duplicate data for critical business rules
        builder.Entity<University>().HasIndex(u => u.EmailDomain).IsUnique();
        builder.Entity<Bid>().HasIndex(b => new { b.GigId, b.StudentId }).IsUnique();
        builder.Entity<Review>().HasIndex(r => new { r.GigId, r.AuthorId, r.SubjectId }).IsUnique();

        // --- 2. Precision & Data Types ---
        // Ensures money is stored with exactly 2 decimal places (Standard for financial apps)
        builder.Entity<Gig>().Property(g => g.Pay).HasPrecision(8, 2);
        builder.Entity<Bid>().Property(b => b.Offer).HasPrecision(8, 2);

        // Converts Enums to Strings in the database (e.g., stores "Open" instead of 0)
        // This makes the database much easier for a human to read and debug.
        builder.Entity<Gig>().Property(g => g.Status).HasConversion<string>();
        builder.Entity<Bid>().Property(b => b.Status).HasConversion<string>();
        builder.Entity<Report>().Property(r => r.Status).HasConversion<string>();

        // --- 3. Relationships & Delete Behavior ---
        // We use 'Restrict' to prevent "Cascade Delete" issues.
        // This prevents a user from being deleted if they still have active gigs or reviews.

        // Gig Ownership & Participants
        builder.Entity<Gig>()
            .HasOne(g => g.Poster)
            .WithMany(u => u.PostedGigs)
            .HasForeignKey(g => g.PosterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Gig>()
            .HasOne(g => g.AcceptedStudent)
            .WithMany()
            .HasForeignKey(g => g.AcceptedStudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reviews
        builder.Entity<Review>()
            .HasOne(r => r.Author)
            .WithMany()
            .HasForeignKey(r => r.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.Subject)
            .WithMany()
            .HasForeignKey(r => r.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Messaging
        builder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Message>()
            .HasOne(m => m.Recipient)
            .WithMany()
            .HasForeignKey(m => m.RecipientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Safety Reports
        builder.Entity<Report>()
            .HasOne(r => r.Reporter)
            .WithMany()
            .HasForeignKey(r => r.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Report>()
            .HasOne(r => r.ReportedUser)
            .WithMany()
            .HasForeignKey(r => r.ReportedUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
