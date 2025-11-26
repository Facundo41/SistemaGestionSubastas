using GestionSubastas.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace GestionSubastas.Data
{
    public class SubastaDbContext : DbContext
    {
        public DbSet<Subasta> Subastas { get; set; }
        public DbSet<Subastador> Subastadores { get; set; }
        public DbSet<Postor> Postores { get; set; }
        public DbSet<Articulo> Articulos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=subastas.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configura la relación Muchos-a-Muchos (M:N) para la lista 'Participantes'
            modelBuilder.Entity<Subasta>()
                .HasMany(s => s.Participantes)
                .WithMany();

            // Configurar los tipos de datos MontoTotal y PujaAumento como REAL (decimal)
            modelBuilder.Entity<Subasta>()
                .Property(s => s.MontoTotal)
                .HasColumnType("REAL");

            modelBuilder.Entity<Subasta>()
                .Property(s => s.PujaAumento)
                .HasColumnType("REAL");

            // Configuración del PostorGanador (puede ser NULL)
            modelBuilder.Entity<Subasta>()
                .HasOne(s => s.PostorGanador)
                .WithMany()
                .HasForeignKey("PostorGanadorId")
                .IsRequired(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
