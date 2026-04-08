using System;

namespace FoodWorld.Models
{
    public class ShoppingItem
    {
        public int Id { get; set; }

        public int Cantitate { get; set; }

        public string Unitate { get; set; }

        public string NumeIngredient { get; set; }

        public bool Cumparat { get; set; } = false;

        public string UserId { get; set; }

        public DateTime DataAdaugare { get; set; } = DateTime.Now;
    }
}