using Microsoft.EntityFrameworkCore;
using SV_piscinas_lib.entidades;
using SV_piscinas_lib.interfaces;
using SV_piscinas_lib.nucleo;

namespace SV_piscinas_lib.implementaciones
{
    public class PiscinasNegocio : IPiscinasNegocio
    {
        private IConexion? iConexion;

        private void ConexionBD()
        {
            this.iConexion = new Conexion();

            this.iConexion.string_conexion =
                Configuraciones.obtener("string_conexion");
        }

        public List<Piscinas> Consultar()
        {
            ConexionBD();

            Auditorias auditoria =
                new Auditorias()
                {
                    Accion = "CONSULTAR",
                    Descripcion =
                        "Consulta de piscinas",
                    FechaIngreso = DateTime.Now
                };

            this.iConexion!.Auditorias!
                .Add(auditoria);

            this.iConexion.SaveChanges();

            return this.iConexion.Piscinas!
                .ToList();
        }

        public Piscinas Guardar(Piscinas entidad)
        {
            ConexionBD();

            if (entidad.Id != 0)
                throw new Exception(
                    "La piscina ya fue guardada");

            if (string.IsNullOrEmpty(entidad.Nombre))
                throw new Exception(
                    "Nombre obligatorio");

            if (entidad.Capacidad <= 0)
                throw new Exception(
                    "Capacidad inválida");

            if (entidad.PrecioIngreso <= 0)
                throw new Exception(
                    "Precio inválido");

            entidad.Fecha = DateTime.Now;

            this.iConexion!.Piscinas!
                .Add(entidad);

            this.iConexion.SaveChanges();

            Auditorias auditoria =
                new Auditorias()
                {
                    Piscina = entidad.Id,
                    Accion = "GUARDAR",
                    Descripcion =
                        $"Piscina registrada: {entidad.Nombre}",
                    FechaIngreso = DateTime.Now
                };

            this.iConexion.Auditorias!
                .Add(auditoria);

            this.iConexion.SaveChanges();

            return entidad;
        }

        public Piscinas Actualizar(Piscinas entidad)
        {
            ConexionBD();

            Piscinas? piscina =
                this.iConexion!.Piscinas!
                .FirstOrDefault(x => x.Id == entidad.Id);

            if (piscina == null)
                throw new Exception("Piscina no encontrada");

            if (string.IsNullOrEmpty(entidad.Nombre))
                throw new Exception("Nombre obligatorio");

            if (entidad.Capacidad <= 0)
                throw new Exception("Capacidad inválida");

            if (entidad.PrecioIngreso <= 0)
                throw new Exception("Precio inválido");

            piscina.Nombre = entidad.Nombre;
            piscina.Capacidad = entidad.Capacidad;
            piscina.PrecioIngreso = entidad.PrecioIngreso;
            piscina.Fecha = DateTime.Now;

            this.iConexion.Entry(piscina).State =
                EntityState.Modified;

            this.iConexion.SaveChanges();

            return piscina;
        }

        public string RegistrarIngreso( int usuarioId, int piscinaId, bool fechaEspecial)
        {
            ConexionBD();

            Usuarios? usuario =
                this.iConexion!.Usuarios!
                .FirstOrDefault(x => x.Id == usuarioId);

            if (usuario == null)
                throw new Exception("Usuario no encontrado");

            Piscinas? piscina =
                this.iConexion.Piscinas!
                .FirstOrDefault(x => x.Id == piscinaId);

            if (piscina == null)
                throw new Exception("Piscina no encontrada");

            int cantidadIngresos =
                this.iConexion.Auditorias!
                .Count(x => x.Piscina == piscinaId);

            if (cantidadIngresos >= piscina.Capacidad)
                throw new Exception("Capacidad máxima alcanzada");

            decimal descuento = 0;

            if (fechaEspecial)
            {
                descuento = 7.5m;
            }
            else if (usuario.Edad < 18)
            {
                descuento = 20m;
            }
            else if (usuario.Edad >= 60)
            {
                descuento = 15m;
            }
            else
            {
                descuento = 5.2m;
            }

            decimal precioOriginal =
                piscina.PrecioIngreso ?? 0;

            decimal precioFinal =
                precioOriginal -
                (precioOriginal * (descuento / 100));

            Auditorias auditoria =
                new Auditorias()
                {
                  Usuario = usuarioId,
                  Piscina = piscinaId,
                  Accion = "INGRESO",
                  Descripcion =
                  $"Ingreso usuario {usuario.Nombre} a piscina {piscina.Nombre}",
                  FechaIngreso = DateTime.Now,
                  PrecioOriginal = precioOriginal,
                  DescuentoAplicado = descuento,
                  PrecioFinal = precioFinal,
                  FechaEspecial = fechaEspecial
                };

            this.iConexion.Auditorias!.Add(auditoria);

            this.iConexion.SaveChanges();

            return
                $"Ingreso registrado correctamente. " +
                $"Total pagado: {precioFinal}";
        }

        public bool Eliminar(int id)
        {
            ConexionBD();

            Piscinas? piscina =
                this.iConexion!.Piscinas!
                .FirstOrDefault(x => x.Id == id);

            if (piscina == null)
                throw new Exception("Piscina no encontrada");

            this.iConexion.Piscinas.Remove(piscina);

            this.iConexion.SaveChanges();

            return true;
        }
    }
}