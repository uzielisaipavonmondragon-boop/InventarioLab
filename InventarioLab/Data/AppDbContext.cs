using InventarioLab.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioLab.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Laboratorio> Laboratorios => Set<Laboratorio>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<Periferico> Perifericos => Set<Periferico>();
    public DbSet<Software> Softwares => Set<Software>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<Mantenimiento> Mantenimientos => Set<Mantenimiento>();
    public DbSet<Alquiler> Alquileres => Set<Alquiler>();
    public DbSet<Configuracion> Configuraciones => Set<Configuracion>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Configuraciones de Equipos
        b.Entity<Equipo>().HasIndex(e => e.NumeroSerie).IsUnique();

        // Configuraciones de Mantenimiento
        b.Entity<Mantenimiento>().Property(m => m.Costo).HasPrecision(12, 2);

        // Configuración adicional para Alquileres (Opcional pero recomendado)
        b.Entity<Alquiler>().Property(a => a.Estado).HasDefaultValue("en uso");
    }
}