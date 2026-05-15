using SV_piscinas_lib.interfaces;
using Microsoft.EntityFrameworkCore;
using SV_piscinas_lib.entidades;

namespace SV_piscinas_lib.implementaciones
{
    public class Conexion : DbContext, IConexion
    {
        public string? string_conexion { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.string_conexion!);

            optionsBuilder.UseQueryTrackingBehavior(
                QueryTrackingBehavior.NoTracking);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Piscinas>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Usuarios>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Auditorias>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Auditorias>()
                .HasOne(x => x._Usuario)
                .WithMany(x => x.Auditorias)
                .HasForeignKey(x => x.Usuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Auditorias>()
                .HasOne(x => x._Piscina)
                .WithMany(x => x.Auditorias)
                .HasForeignKey(x => x.Piscina)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Piscinas>? Piscinas { get; set; }

        public DbSet<Auditorias>? Auditorias { get; set; }

        public DbSet<Usuarios>? Usuarios { get; set; }
    }
}