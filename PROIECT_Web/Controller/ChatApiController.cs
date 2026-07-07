using FoodWorld.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FoodWorld.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/chat")]
    public class ChatApiController : ControllerBase
    {
        private readonly FoodWorldContext _context;

        public ChatApiController(
            FoodWorldContext context)
        {
            _context = context;
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult>
            GetUnreadCount()
        {
            var currentUserId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var count =
                await _context.UserMessages
                .CountAsync(m =>
                    m.ReceiverId == currentUserId &&
                    !m.IsRead);

            return Ok(count);
        }
    }
}