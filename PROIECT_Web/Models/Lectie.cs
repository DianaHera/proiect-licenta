using System;
using System.ComponentModel.DataAnnotations;

namespace FoodWorld.Models
{
    public class Lectie
    {
        public int Id { get; set; }

        [Required]
        public string Titlu { get; set; } = string.Empty;

        [Required]
        public string Continut { get; set; } = string.Empty;

        public DateTime DataPublicare { get; set; } = DateTime.Now;
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
