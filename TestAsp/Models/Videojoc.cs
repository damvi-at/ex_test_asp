using System.ComponentModel.DataAnnotations;

namespace Videojocs.Models {
    public class Videojoc {
        public int VideojocID { get; set; }

        [Required, MaxLength(100)]
        public required string Titol { get; set; }

        [Range(0, 100)]
        public decimal Preu { get; set; }

        public Plataforma Plataforma { get; set; }

        public DateTime DataLlancament { get; set; }

        public int UnitatsVenudes { get; set; }

        public required virtual Estudi Estudi { get; set; }

        public Videojoc() {
            UnitatsVenudes = 0;
        }
    }
}
