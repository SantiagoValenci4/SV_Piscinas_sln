using SV_piscinas_lib.entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace SV_piscinas_lib.interfaces
{
    public interface IConexion
    {
        string? string_conexion { get; set; }

        DbSet<Piscinas>? Piscinas { get; set; }
        DbSet<Auditorias>? Auditorias { get; set; }

        DbSet<Usuarios>? Usuarios { get; set; }

        EntityEntry<T> Entry<T>(T entity) where T : class;
        int SaveChanges();
    }
}