using SV_piscinas_lib.entidades;

namespace SV_piscinas_lib.interfaces
{
    public interface IPiscinasNegocio
    {
        List<Piscinas> Consultar();

        Piscinas Guardar(Piscinas entidad);

        Piscinas Actualizar(Piscinas entidad);

        bool Eliminar(int id);

        string RegistrarIngreso(  int usuarioId, int piscinaId, bool fechaEspecial);
    }
}