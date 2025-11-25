namespace PROIECT_Web.Models
{
    public class RetetaCategorie
    {
        public int RetetaId { get; set; }
        public Reteta Reteta { get; set; } = null!;

        public int CategorieId { get; set; }
        public Categorie Categorie { get; set; } = null!;
    }
}
