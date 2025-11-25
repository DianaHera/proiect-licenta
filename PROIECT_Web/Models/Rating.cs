namespace PROIECT_Web.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public int? RetetaId { get; set; }
        public Reteta? Reteta { get; set; }

        public int? LectieId { get; set; }
        public Lectie? Lectie { get; set; }

        public string UserId { get; set; } = null!;
        public int Valoare { get; set; } // între 1 și 5
    }
}
