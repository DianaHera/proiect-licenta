namespace FoodWorld.Models
{
    public class ConversationPreview
    {
        public int ConversationId { get; set; }

        public string Username { get; set; } = "";

        public string LastMessage { get; set; } = "";
        
        public int UnreadCount { get; set; }
    }
}