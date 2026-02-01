using Microsoft.EntityFrameworkCore;
using OficiosLocales.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficiosLocales.Infrastructure.Contexts
{
    public class OficiosContext : DbContext
    {
        public DbSet<Professional> Professionals { get; set; }
        public DbSet<Trade> Trades { get; set; }
        public DbSet<City> Cities { get; set; }

        public OficiosContext() { }

        public OficiosContext(DbContextOptions<OficiosContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=OficiosLocalesDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True");
                //optionsBuilder.UseSqlServer("Server=localhost;Database=OficiosLocalesDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Professional>()
                .HasMany(p => p.Trades)
                .WithMany(t => t.Professionals)
                .UsingEntity(j => j.ToTable("ProfessionalTrades"));

            modelBuilder.Entity<Professional>()
                .HasOne(p => p.City)
                .WithMany(c => c.Professionals)
                .HasForeignKey(p => p.CityId);

            modelBuilder.Entity<City>().HasData(
                new City { Id = 1, Name = "Guayaquil", Active = true },
                new City { Id = 2, Name = "Quito", Active = true },
                new City { Id = 3, Name = "Cuenca", Active = true }
            );

            modelBuilder.Entity<Trade>().HasData(
                new Trade { Id = 1, Name = "Gasfitero", Description = "Reparación de tuberías y grifos", Active = true },
                new Trade { Id = 2, Name = "Electricista", Description = "Instalaciones eléctricas y reparaciones", Active = true },
                new Trade { Id = 3, Name = "Albañil", Description = "Construcción y reparación de muros/pisos", Active = true },
                new Trade { Id = 4, Name = "Limpieza", Description = "Servicios de limpieza general", Active = true }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
