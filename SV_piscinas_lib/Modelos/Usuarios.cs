using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SV_piscinas_lib.entidades
{

    public class Usuarios
    {
        [Key] public int Id { get; set; }
        public string? Nombre { get; set; }
        public int? Edad { get; set; }
        public bool? Activo { get; set; }
        public DateTime? FechaIngreso{ get; set; } = DateTime.Now;

        [NotMapped] public List<Auditorias>? Auditorias { get; set; }


    }
}