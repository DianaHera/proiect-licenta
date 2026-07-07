using FoodWorld.Data;
using FoodWorld.Hubs;
using FoodWorld.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FoodWorld.Pages.Chat
{
    public class IndexModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(
            FoodWorldContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<ConversationPreview> Conversations { get; set; } = new();

        public List<UserMessage> Messages { get; set; } = new();

        public int SelectedConversationId { get; set; }

        public string CurrentUserId { get; set; } = "";

        public string ReceiverId { get; set; } = "";

        public bool IsReceiverOnline { get; set; }

        public async Task OnGetAsync(int? conversationId)
        {
            CurrentUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            if (string.IsNullOrEmpty(CurrentUserId))
                return;

            var conversations = await _context.Conversations
                .Where(c =>
                    c.User1Id == CurrentUserId ||
                    c.User2Id == CurrentUserId)
                .ToListAsync();

            foreach (var conversation in conversations)
            {
                var otherUserId =
                    conversation.User1Id == CurrentUserId
                    ? conversation.User2Id
                    : conversation.User1Id;

                var otherUser =
                    await _userManager.FindByIdAsync(otherUserId);

                var lastMessage = await _context.UserMessages
                    .Where(m => m.ConversationId == conversation.Id)
                    .OrderByDescending(m => m.SentAt)
                    .FirstOrDefaultAsync();

                Conversations.Add(new ConversationPreview
                {
                    ConversationId = conversation.Id,
                    Username = otherUser?.UserName ?? "Unknown",
                    LastMessage = lastMessage?.Text ?? "No messages yet",
                    UnreadCount = await _context.UserMessages
                    .CountAsync(m =>
                    m.ConversationId == conversation.Id &&
                    m.ReceiverId == CurrentUserId && !m.IsRead)
                });
            }

            if (conversationId.HasValue)
            {
                SelectedConversationId = conversationId.Value;

                var selectedConversation =
                    await _context.Conversations
                    .FirstOrDefaultAsync(c =>
                        c.Id == SelectedConversationId);

                if (selectedConversation != null)
                {

                    ReceiverId =
                        selectedConversation.User1Id == CurrentUserId
                        ? selectedConversation.User2Id
                        : selectedConversation.User1Id;
                    IsReceiverOnline =
                    ChatHub.IsUserOnlineStatic(ReceiverId);
                }
                var unreadMessages = await _context.UserMessages
                    .Where(m =>
                    m.ConversationId == SelectedConversationId &&
                    m.ReceiverId == CurrentUserId &&
                    !m.IsRead)
                    .ToListAsync();

                foreach (var message in unreadMessages)
                {
                    message.IsRead = true;
                }

                await _context.SaveChangesAsync();

                Messages = await _context.UserMessages
                    .Include(m => m.ReplyToMessage)
                    .Where(m =>
                            m.ConversationId == SelectedConversationId)
                    .OrderBy(m => m.SentAt)
                    .ToListAsync();
            }
        }
    }
}