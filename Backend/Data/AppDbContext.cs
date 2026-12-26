using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

// The database. Every DbSet below becomes a table.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Application> Applications => Set<Application>();
}
