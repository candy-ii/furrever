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
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();   // reads the login cookie on each request
app.UseAuthorization();    // enforces [Authorize]

app.MapControllers();

app.Run();
