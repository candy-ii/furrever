using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]   // -> /api/category
public class CategoryController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoryController(AppDbContext db) => _db = db;

    // GET /api/category — list all forum categories alphabetically.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ForumCategory>>> GetAll() =>
        await _db.ForumCategories
            .OrderBy(c => c.Name)
            .ToListAsync();

    // POST /api/category — create a new forum category (Admin, FR19).
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ForumCategory>> Create([FromBody] CategoryRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequest("Category name is required.");

        var name = req.Name.Trim();
        var exists = await _db.ForumCategories
            .AnyAsync(c => c.Name.ToLower() == name.ToLower());

        if (exists)
            return Conflict("A category with that name already exists.");

        var category = new ForumCategory
        {
            Name = name,
            Description = req.Description?.Trim() ?? "",
            CreatedAt = DateTime.UtcNow
        };

        _db.ForumCategories.Add(category);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = category.Id }, category);
    }

    // DELETE /api/category/{id} — delete a forum category (Admin, FR19).
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.ForumCategories.FindAsync(id);
        if (category is null) return NotFound();

        _db.ForumCategories.Remove(category);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class CategoryRequest
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}
