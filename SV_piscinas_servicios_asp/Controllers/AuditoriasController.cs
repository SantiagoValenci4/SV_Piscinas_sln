using Microsoft.AspNetCore.Mvc;
using SV_piscinas_lib.entidades;
using SV_piscinas_lib.implementaciones;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuditoriasController : ControllerBase
    {
        [HttpGet]
        public List<Auditorias> Consultar()
        {
            Conexion conexion = new Conexion();

            conexion.string_conexion =
                SV_piscinas_lib.nucleo.Configuraciones
                .obtener("string_conexion");

            return conexion.Auditorias!
                .ToList();
        }
    }
}