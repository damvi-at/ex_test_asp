using System.ComponentModel.DataAnnotations;

namespace Videojocs.Models {
    public class Estudi {
        public int EstudiID { get; set; }

        [Required, MaxLength(100)]
        public string Nom { get; set; }

        [Required, MaxLength(50)]
        public string Pais { get; set; }

        [Range(1970, 2026)]
        public int AnyFundacio { get; set; }

        public virtual ICollection<Videojoc> Videojocs { get; set; }

        public Estudi() {
            Videojocs = new HashSet<Videojoc>();
        }
    }
}
