using System.Data.Entity;
using DiseñadorCasas2D.Domain.Entities;

namespace DiseñadorCasas2D.Infrastructure.Context
{
    public class DesignerDbContext : DbContext
    {
        public DesignerDbContext() : base("name=DesignerDb") { }

        public DbSet<Casa> Casas { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Habitacion>()
                .HasRequired(h => h.Casa)
                .WithMany(c => c.Habitaciones)
                .HasForeignKey(h => h.CasaId)
                .WillCascadeOnDelete(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}


