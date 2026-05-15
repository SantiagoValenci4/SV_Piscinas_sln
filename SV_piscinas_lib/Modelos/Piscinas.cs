using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SV_piscinas_lib.entidades
{


    public class Piscinas
    {
        [Key] public int Id { get; set; }
        public string? Nombre { get; set; }
        public decimal? PrecioIngreso { get; set; }
        public decimal? Descuento { get; set; }
        public int Capacidad { get; set; }
        public DateTime? Fecha { get; set; }

        [NotMapped] public List<Auditorias>? Auditorias { get; set; }


    }
}