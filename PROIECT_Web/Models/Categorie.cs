using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PROIECT_Web.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;

        public ICollection<RetetaCategorie> ReteteCategorii { get; set; } = new List<RetetaCategorie>();

    }

}
