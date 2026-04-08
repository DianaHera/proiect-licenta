using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace FoodWorld.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }
        public string? Bio { get; set; }

        // calea relativă către poza de profil (ex: "/images/profiles/1234.jpg")
        public string? ProfileImagePath { get; set; }

        public ICollection<Reteta> Retete { get; set; } = new List<Reteta>();
        public ICollection<Lectie> Lectii { get; set; } = new List<Lectie>();
        public ICollection<Follow>? Followers { get; set; }   // cei care mă urmăresc
        public ICollection<Follow>? Following { get; set; }   // pe cine urmăresc eu
    }
}
