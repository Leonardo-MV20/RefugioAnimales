using System.Data.Entity;
using RefugioAnimal.Domain.Entities;

namespace RefugioAnimal.Infrastructure.Data
{
    public class RefugioContext : DbContext
    {
        public RefugioContext()
            : base("name=RefugioConnection")
        {
        }

        public DbSet<Mascota> Mascotas { get; set; }

        public DbSet<HistorialCuidado> HistorialCuidados { get; set; }

        public DbSet<Adoptante> Adoptantes { get; set; }

        public DbSet<SolicitudAdopcion> SolicitudesAdopcion { get; set; }

        public DbSet<Donacion> Donaciones { get; set; }

        public DbSet<ArticuloInventario> ArticulosInventario { get; set; }

        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HistorialCuidado>()
                .ToTable("HistorialCuidados");

            modelBuilder.Entity<HistorialCuidado>()
                .HasRequired(h => h.Mascota)
                .WithMany(m => m.HistorialCuidados)
                .HasForeignKey(h => h.MascotaId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SolicitudAdopcion>()
                .ToTable("SolicitudesAdopcion");

            modelBuilder.Entity<SolicitudAdopcion>()
                .HasRequired(s => s.Adoptante)
                .WithMany(a => a.SolicitudesAdopcion)
                .HasForeignKey(s => s.AdoptanteId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SolicitudAdopcion>()
                .HasRequired(s => s.Mascota)
                .WithMany(m => m.SolicitudesAdopcion)
                .HasForeignKey(s => s.MascotaId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Donacion>()
                .ToTable("Donaciones");

            modelBuilder.Entity<Donacion>()
                .HasOptional(d => d.Adoptante)
                .WithMany()
                .HasForeignKey(d => d.AdoptanteId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ArticuloInventario>()
                .ToTable("ArticulosInventario");

            modelBuilder.Entity<MovimientoInventario>()
                .ToTable("MovimientosInventario");

            modelBuilder.Entity<MovimientoInventario>()
                .HasRequired(m => m.ArticuloInventario)
                .WithMany(a => a.MovimientosInventario)
                .HasForeignKey(m => m.ArticuloInventarioId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}