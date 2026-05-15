using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV_piscinas_lib.entidades
{
    public class Auditorias
    {
        [Key]
        public int Id { get; set; }
        public int? Usuario { get; set; }
        public int? Piscina { get; set; }
        public string? Accion { get; set; }
        public string? Descripcion { get; set; }
        public DateTime? FechaIngreso { get; set; } =
            DateTime.Now;
        public decimal PrecioOriginal { get; set; }
        public decimal DescuentoAplicado { get; set; }
        public decimal PrecioFinal { get; set; }
        public bool FechaEspecial { get; set; }
        [ForeignKey("Usuario")]
        public Usuarios? _Usuario { get; set; }
        [ForeignKey("Piscina")]
        public Piscinas? _Piscina { get; set; }
    }
}