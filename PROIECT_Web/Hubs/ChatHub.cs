using FoodWorld.Data;
using FoodWorld.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FoodWorld.Hubs
{
    public class ChatHub : Hub
    {
        private readonly FoodWorldContext _context;
        public static readonly Dictionary<string, string>
            ConnectedUsers = new();

        public ChatHub(FoodWorldContext context)
        {
            _context = context;
        }
        public static bool IsUserOnlineStatic(string userId)
        {
            return ConnectedUsers.ContainsKey(userId);
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;

            if (!string.IsNullOrEmpty(userId))
            {
                ConnectedUsers[userId] = Context.ConnectionId;

                await Clients.All.SendAsync(
                    "UserOnline",
                    userId);
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(
            Exception? exception)
        {
            var userId = Context.UserIdentifier;

            if (!string.IsNullOrEmpty(userId))
            {
                ConnectedUsers.Remove(userId);

                await Clients.All.SendAsync(
                    "UserOffline",
                    userId);
            }

            await base.OnDisconnectedAsync(exception);
        }
        public async Task JoinConversation(int conversationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"conversation-{conversationId}");
        }

        public async Task SendMessage(int conversationId, string senderId, string receiverId, string text, int? replyToMessageId)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            var message = new UserMessage
            {
                ConversationId = conversationId,
                SenderId = senderId,
                ReceiverId = receiverId,
                Text = text,
                ReplyToMessageId = replyToMessageId,
                SentAt = DateTime.Now
            };

            _context.UserMessages.Add(message);
            await _context.SaveChangesAsync();

            await Clients.Group($"conversation-{conversationId}")
                .SendAsync("ReceiveMessage", new
                {
                    id = message.Id,
                    conversationId = message.ConversationId,
                    senderId = message.SenderId,
                    receiverId = message.ReceiverId,
                    text = message.Text,
                    sentAt = message.SentAt.ToString("HH:mm")
                });
            await Clients.User(receiverId)
                    .SendAsync("NewNotification", new
                    {
                         senderId,
                             text
                    });
        }
        public bool IsUserOnline(string userId)
        {
            return ConnectedUsers.ContainsKey(userId);
        }
        public async Task Typing(
        int conversationId,
        string username)
        {
            await Clients
                .Group($"conversation-{conversationId}")
                .SendAsync("UserTyping", username);
        }
        public async Task EditMessage(
    int messageId,
    string newText)
        {
            var message = await _context.UserMessages
                .FirstOrDefaultAsync(m => m.Id == messageId);

            if (message == null)
                return;

            message.Text = newText;
            message.IsEdited = true;
            message.EditedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            await Clients.Group(
                $"conversation-{message.ConversationId}")
                .SendAsync("MessageEdited", new
                {
                    messageId,
                    text = newText
                });
        }
        public async Task DeleteMessage(int messageId)
        {
            var message = await _context.UserMessages
                .FirstOrDefaultAsync(m => m.Id == messageId);

            if (message == null)
                return;

            message.IsDeleted = true;

            await _context.SaveChangesAsync();

            await Clients.Group(
                $"conversation-{message.ConversationId}")
                .SendAsync("MessageDeleted", messageId);
        }
    }
}