using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROIECT_Web.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int? RetetaId { get; set; }
        public Reteta? Reteta { get; set; }

        public int? LectieId { get; set; }
        public Lectie? Lectie { get; set; }
    }
}
