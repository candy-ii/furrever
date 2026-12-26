using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// FR13: every endpoint here needs a login and only ever works on the logged-in user's own conversations, where userId is
// always the other person's id
[ApiController]
[Authorize]
[Route("api/[controller]")]   // becomes /api/message
public class MessageController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IHubContext<ChatHub> _hub; // reaches the browsers that are connected to ChatHub

    public MessageController(AppDbContext db, IHubContext<ChatHub> hub) => (_db, _hub) = (db, hub);

    // get /api/message, which gives every conversation with its newest message, with the latest one first
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var myId = CurrentUserId();
        var conversations = await _db.Conversations
            .Where(c => c.User1Id == myId || c.User2Id == myId)
            .Select(c => new
            {
                OtherId = c.User1Id == myId ? c.User2Id : c.User1Id,
                Last = c.Messages.OrderByDescending(m => m.SentAt).First(),
                UnreadCount = c.Messages.Count(m => !m.IsRead && m.SenderId != myId),
            })
            .ToListAsync();

        var otherIds = conversations.Select(c => c.OtherId).ToList();
        var others = await _db.Users.Where(u => otherIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

        return Ok(conversations.OrderByDescending(c => c.Last.SentAt).Select(c => new
        {
            User = ToResponse(c.OtherId, others.GetValueOrDefault(c.OtherId)),
            LastMessage = ToResponse(c.Last),
            c.UnreadCount,
        }));
    }

    // get /api/message/{userId}, which gives the messages with one person, with the oldest first, and none when they
    // haven't talked yet
    [HttpGet("{userId:int}")]
    public async Task<IActionResult> Get(int userId)
    {
        if (userId == CurrentUserId()) return BadRequest("You can't message yourself.");

        var other = await _db.Users.FindAsync(userId);
        var conversation = await FindConversation(userId);
        if (other == null && conversation == null) return NotFound("User not found.");

        return Ok(new
        {
            User = ToResponse(userId, other),
            Messages = (conversation?.Messages ?? new()).OrderBy(m => m.SentAt).Select(ToResponse),
        });
    }

    // post /api/message/{userId}, which creates the conversation when this is the first message
    [HttpPost("{userId:int}")]
    public async Task<IActionResult> Send(int userId, MessageRequest req)
    {
        var myId = CurrentUserId();
        if (userId == myId) return BadRequest("You can't message yourself.");
        if (!await _db.Users.AnyAsync(u => u.Id == userId)) return NotFound("User not found.");

        var conversation = await FindConversation(userId);
        if (conversation == null)
        {
            conversation = new Conversation { User1Id = Math.Min(myId, userId), User2Id = Math.Max(myId, userId) };
            _db.Conversations.Add(conversation);
        }

        var message = new Message { SenderId = myId, Text = req.Text.Trim() };
        conversation.Messages.Add(message);
        await _db.SaveChangesAsync();

        // shows it on the other person's screen straight away, and does nothing when they are offline, since it is already
        // saved and will be there the next time they open the site
        await _hub.Clients.User(userId.ToString()).SendAsync("NewMessage", ToResponse(message));
        return Ok(ToResponse(message));
    }

    // put /api/message/{userId}/read, which marks everything the other person sent as read
    [HttpPut("{userId:int}/read")]
    public async Task<IActionResult> MarkAsRead(int userId)
    {
        var conversation = await FindConversation(userId);
        foreach (var message in conversation?.Messages.Where(m => m.SenderId == userId) ?? []) message.IsRead = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // finds the logged-in user's conversation with this person, or null when they haven't talked yet
    private async Task<Conversation?> FindConversation(int userId)
    {
        var (lowId, highId) = (Math.Min(CurrentUserId(), userId), Math.Max(CurrentUserId(), userId));
        return await _db.Conversations
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.User1Id == lowId && c.User2Id == highId);
    }

    // reads the user's id from the login cookie
    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // the other person, where user is null when they have deleted their account
    private static object ToResponse(int id, User? user) => new
    {
        Id = id,
        Name = user?.FirstName ?? "[Deleted User]",
        user?.ProfilePictureUrl,
        IsDeleted = user == null,
    };

    private static object ToResponse(Message message) => new
    {
        message.Id, message.SenderId, message.Text, message.SentAt,
    };
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record MessageRequest(
    [Required, StringLength(1000, ErrorMessage = "The message can be at most 1000 characters long.")] string Text);
