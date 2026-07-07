using System.ComponentModel.DataAnnotations;

namespace FoodWorld.Models
{
    public class Conversation
    {
        public int Id { get; set; }

        [Required]
        public string User1Id { get; set; } = string.Empty;

        [Required]
        public string User2Id { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<UserMessage> Messages { get; set; }
            = new List<UserMessage>();
    }
}