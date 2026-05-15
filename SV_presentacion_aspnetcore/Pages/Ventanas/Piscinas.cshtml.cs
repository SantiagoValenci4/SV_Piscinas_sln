using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SV_piscinas_lib.entidades;
using SV_piscinas_lib.implementaciones;
using SV_piscinas_lib.nucleo;

namespace SV_presentacion_aspnetcore.Pages.Ventanas
{
    public class PiscinasModel : PageModel
    {
        public List<Piscinas>? List { get; set; }

        [BindProperty]
        public int UsuarioId { get; set; }

        [BindProperty]
        public int PiscinaId { get; set; }

        [BindProperty]
        public bool FechaEspecial { get; set; }

        public string? Mensaje { get; set; }

        public void OnGet()
        {
            CargarPiscinas();
        }

        public void OnPost()
        {
            try
            {
                PiscinasNegocio negocio =
                    new PiscinasNegocio();

                Mensaje =
                    negocio.RegistrarIngreso(
                        UsuarioId,
                        PiscinaId,
                        FechaEspecial);

                CargarPiscinas();
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;

                CargarPiscinas();
            }
        }

        private void CargarPiscinas()
        {
            Conexion conexion = new Conexion();

            conexion.string_conexion =
                Configuraciones.obtener(
                    "string_conexion");

            this.List =
                conexion.Piscinas!
                .ToList();
        }
    }
}