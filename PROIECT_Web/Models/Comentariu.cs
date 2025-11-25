using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROIECT_Web.Models
{
    public class Comentariu
    {
        public int Id { get; set; }
        public string? UserName { get; set; }


        [Required]
        public string Continut { get; set; } = string.Empty;

        public DateTime Data { get; set; } = DateTime.Now;

        // User
        public string? UserId { get; set; }

        // Comentariu la Reteta
        public int? RetetaId { get; set; }
        public Reteta? Reteta { get; set; }

        // Comentariu la Lectie
        public int? LectieId { get; set; }
        public Lectie? Lectie { get; set; }
    }
}
