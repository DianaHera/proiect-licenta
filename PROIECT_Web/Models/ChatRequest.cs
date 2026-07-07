namespace FoodWorld.Models
{
    public class ChatRequest
    {
        public List<Message> Messages { get; set; }
    }

    public class Message
    {
        public string Role { get; set; } // "user" sau "assistant"
        public string Content { get; set; }
    }
}