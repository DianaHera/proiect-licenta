using System;
using System.ComponentModel.DataAnnotations;

namespace PROIECT_Web.Models
{
    public class Lectie
    {
        public int Id { get; set; }

        [Required]
        public string Titlu { get; set; } = string.Empty;

        [Required]
        public string Continut { get; set; } = string.Empty;

        public DateTime DataPublicare { get; set; } = DateTime.Now;
    }
}
