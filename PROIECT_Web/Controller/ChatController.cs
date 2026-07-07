using FoodWorld.Data;
using FoodWorld.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace FoodWorld.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class ChatController : Controller
    {
        private readonly FoodWorldContext _context;

        public ChatController(FoodWorldContext context)
        {
            _context = context;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartConversation(string otherUserId)
        {
            var currentUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            if (string.IsNullOrEmpty(otherUserId))
                return BadRequest("Nu am primit ID-ul utilizatorului.");

            if (currentUserId == otherUserId)
                return BadRequest("Nu poți începe conversație cu tine.");

            var existingConversation = await _context.Conversations
                .FirstOrDefaultAsync(c =>
                    (c.User1Id == currentUserId &&
                     c.User2Id == otherUserId)
                    ||
                    (c.User1Id == otherUserId &&
                     c.User2Id == currentUserId));

            if (existingConversation != null)
            {
                return Redirect($"/Chat?conversationId={existingConversation.Id}");
            }

            var conversation = new Conversation
            {
                User1Id = currentUserId,
                User2Id = otherUserId,
                CreatedAt = DateTime.Now
            };

            _context.Conversations.Add(conversation);

            await _context.SaveChangesAsync();

            return Redirect($"/Chat?conversationId={conversation.Id}");
        }
    }
}