using System;
using System.ComponentModel.DataAnnotations;

namespace FoodWorld.Models
{
    public class Reteta
    {
        public int Id { get; set; }

        [Required]
        public string? Titlu { get; set; }

        [Required]
        public string? Ingrediente { get; set; }

        [Required]
        public string? Instructiuni { get; set; }

        [Display(Name = "Data publicării")]

        public DateTime DataPublicare { get; set; } = DateTime.Now;

        public string? Categorie { get; set; } // ex: „Desert”, „Aperitiv”, „Vegan”

        public ICollection<RetetaCategorie> ReteteCategorii { get; set; } = new List<RetetaCategorie>();

        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }

        public int DurataMinute { get; set; }

        public Dificultate Dificultate { get; set; }

        public int Portii { get; set; }

        public string? ImagineUrl { get; set; }


    }
}
