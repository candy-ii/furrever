using Backend.Data;
using Backend.Models;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;

// Reads Backend/.env into environment variables. Copy .env.example to .env and
// fill in your own Postgres credentials; .env is never committed.
Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// --- Postgres -------------------------------------------------------------
var connectionString =
    $"Host={Env.GetString("POSTGRES_HOST", "localhost")};" +
    $"Port={Env.GetInt("POSTGRES_PORT", 5432)};" +
    $"Database={Env.GetString("POSTGRES_DB")};" +
    $"Username={Env.GetString("POSTGRES_USER")};" +
    $"Password={Env.GetString("POSTGRES_PASSWORD")}";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Apply any migrations that haven't run yet (creating the database first if
// needed), then drop in two sample rows so the frontend has something to show.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Pets.Any())
    {
        db.Pets.AddRange(
            new Pet { Name = "Biscuit", Species = "Dog" },
            new Pet { Name = "Miso", Species = "Cat" });
        db.SaveChanges();
    }

    // Seed one sample blog post so the blog page isn't empty on first run.
    if (!db.BlogPosts.Any())
    {
        db.BlogPosts.Add(new BlogPost
        {
            Title = "Welcome to Furrever!",
            Content = "<p>Welcome to the <strong>Furrever</strong> blog! "
                    + "Here we'll share tips on pet care, adoption stories, "
                    + "and community updates. Stay tuned!</p>",
            AuthorName = "Admin",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        db.SaveChanges();
    }

    // Seed sample forum threads so the forum page isn't empty on first run.
    if (!db.ForumThreads.Any())
    {
        var thread1 = new ForumThread
        {
            Title = "Tips for first-time cat adopters?",
            Content = "I am adopting a 6-month-old rescue kitten this weekend. What essentials should I prepare at home?",
            AuthorName = "Afnan",
            Category = "Pet Care",
            CreatedAt = DateTime.UtcNow.AddHours(-3),
            UpdatedAt = DateTime.UtcNow.AddHours(-3)
        };
        var thread2 = new ForumThread
        {
            Title = "Recommended vets around Dhaka?",
            Content = "Looking for reliable vaccination and general checkup clinics for my dog Biscuit.",
            AuthorName = "Sarah",
            Category = "Health & Vets",
            CreatedAt = DateTime.UtcNow.AddHours(-1),
            UpdatedAt = DateTime.UtcNow.AddHours(-1)
        };
        db.ForumThreads.AddRange(thread1, thread2);
        db.SaveChanges();

        db.Replies.Add(new Reply
        {
            ForumThreadId = thread1.Id,
            Content = "Get a litter box, scratching post, and give them a quiet room for the first two days so they feel safe!",
            AuthorName = "Sarah",
            CreatedAt = DateTime.UtcNow.AddHours(-2),
            UpdatedAt = DateTime.UtcNow.AddHours(-2)
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
