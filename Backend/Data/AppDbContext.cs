using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

// The database. Every DbSet below becomes a table.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<BlogReaction> BlogReactions => Set<BlogReaction>();
    public DbSet<ForumThread> ForumThreads => Set<ForumThread>();
    public DbSet<ForumCategory> ForumCategories => Set<ForumCategory>();
    public DbSet<Reply> Replies => Set<Reply>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Listing> Listings => Set<Listing>();

    // settings that EF can't work out from the models by itself
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // registers AdoptionListing as a kind of Listing, and since User has no list pointing back,
        // EF has to be told that the applicants are a many-to-many link (one user can apply to many
        // listings, and one listing can have many applicants)
        modelBuilder.Entity<AdoptionListing>()
            .HasMany(l => l.AdoptionApplicants)
            .WithMany()
            .UsingEntity("AdoptionApplicants");   // the name of the hidden table
    }
}
