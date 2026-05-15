using SV_piscinas_lib.implementaciones;
using SV_piscinas_lib.interfaces;
using Microsoft.AspNetCore.Mvc;
using SV_piscinas_lib.entidades;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PiscinasController : ControllerBase
    {
        private IPiscinasNegocio? IPiscinasNegocio;

        public PiscinasController()
        {
            this.IPiscinasNegocio = new PiscinasNegocio();
        }

        [HttpGet]
        public List<Piscinas> Consultar()
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");

            return this.IPiscinasNegocio
                .Consultar();
        }

        [HttpPost]
        public Piscinas Guardar([FromBody] Piscinas entidad)
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");

            return this.IPiscinasNegocio
                .Guardar(entidad);
        }

        [HttpPut]
        public Piscinas Actualizar([FromBody] Piscinas entidad)
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");

            return this.IPiscinasNegocio
                .Actualizar(entidad);
        }

        [HttpPost]
        public string RegistrarIngreso(
            int usuarioId,
            int piscinaId,
            bool fechaEspecial)
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");

            return this.IPiscinasNegocio
                .RegistrarIngreso(
                    usuarioId,
                    piscinaId,
                    fechaEspecial);
        }

        [HttpDelete]
        public bool Eliminar(int id)
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");

            return this.IPiscinasNegocio
                .Eliminar(id);
        }
    }
}