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
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<Favourite> Favourites => Set<Favourite>();
    public DbSet<Fundraiser> Fundraisers => Set<Fundraiser>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<LostFoundPost> LostFoundPosts => Set<LostFoundPost>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
}
