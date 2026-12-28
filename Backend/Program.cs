using Backend.Controllers;
using Backend.Data;
using Backend.Models;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

// Reads Backend/.env into environment variables. Copy .env.example to .env and
// fill in your own Postgres credentials; .env is never committed.
Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();   // live chat messages
builder.Services.AddOpenApi();

// --- Login (cookies) --------------------------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromDays(14);  // stay logged in 14 days...
        options.SlidingExpiration = true;                // ...renewed while the site is used
        // This is an API, so answer 401/403 instead of redirecting to a login page.
        options.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
        options.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
    });
builder.Services.AddAuthorization();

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
// needed).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // adds the made-up test data, which only happens once and never on a real deployment
    if (app.Environment.IsDevelopment())
    {
        DbSeeder.Seed(db);
        DbSeeder.SeedAdmin(db);
        DbSeeder.SeedFundraisers(db);
        DbSeeder.SeedLostFound(db);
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

    // Seed default forum categories so ForumPage and ThreadForm have categories on first run.
    if (!db.ForumCategories.Any())
    {
        db.ForumCategories.AddRange(
            new ForumCategory { Name = "General", Description = "General pet discussions and community chat" },
            new ForumCategory { Name = "Pet Care", Description = "Nutrition, training, and daily care tips" },
            new ForumCategory { Name = "Health & Vets", Description = "Vet recommendations, vaccinations, and health questions" },
            new ForumCategory { Name = "Adoption Advice", Description = "Guidance for adopters and foster parents" });
        db.SaveChanges();
    }

    // Seed sample forum threads so the forum page isn't empty on first run, written by the
    // first two accounts, since every thread needs a real user as its author.
    var authors = db.Users.OrderBy(u => u.Id).Take(2).ToList();
    if (!db.ForumThreads.Any() && authors.Count == 2)
    {
        var thread1 = new ForumThread
        {
            Title = "Tips for first-time cat adopters?",
            Content = "I am adopting a 6-month-old rescue kitten this weekend. What essentials should I prepare at home?",
            Author = authors[0],
            Category = "Pet Care",
            CreatedAt = DateTime.UtcNow.AddHours(-3),
            UpdatedAt = DateTime.UtcNow.AddHours(-3)
        };
        var thread2 = new ForumThread
        {
            Title = "Recommended vets around Dhaka?",
            Content = "Looking for reliable vaccination and general checkup clinics for my dog Biscuit.",
            Author = authors[1],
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
            Author = authors[1],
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

app.UseAuthentication();   // reads the login cookie on each request
app.UseAuthorization();    // enforces [Authorize]

app.MapControllers();
app.MapHub<ChatHub>("/api/chathub");   // the address the frontend connects to for live chat messages

app.Run();
