using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]   // becomes /api/notification
public class NotificationController : ControllerBase
{
    // get /api/notification, which is always empty for now, since nothing sends or saves notifications yet
    [HttpGet]
    public IActionResult GetAll() => Ok(Array.Empty<Notification>());
}
