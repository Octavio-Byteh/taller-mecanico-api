using Microsoft.EntityFrameworkCore;
using TallerMecanico.Api.Models;

namespace TallerMecanico.Api.Data;

/// <summary>
/// Contexto de EF Core. El esquema se crea con los scripts de la carpeta /database,
/// por eso aquí se mapean de forma explícita los nombres de tablas y longitudes.
/// </summary>
public class TallerDbContext(DbContextOptions<TallerDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<OrdenServicio> OrdenesServicio => Set<OrdenServicio>();
    public DbSet<DetalleOrden> DetallesOrden => Set<DetalleOrden>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Clientes");
            e.Property(c => c.Nombre).HasMaxLength(120).IsRequired();
            e.Property(c => c.Telefono).HasMaxLength(20).IsRequired();
            e.Property(c => c.Email).HasMaxLength(150);
        });

        modelBuilder.Entity<Vehiculo>(e =>
        {
            e.ToTable("Vehiculos");
            e.Property(v => v.Marca).HasMaxLength(50).IsRequired();
            e.Property(v => v.Modelo).HasMaxLength(50).IsRequired();
            e.Property(v => v.Placas).HasMaxLength(15).IsRequired();
            e.Property(v => v.Vin).HasMaxLength(17);
            e.HasIndex(v => v.Placas).IsUnique();
            e.HasOne(v => v.Cliente)
                .WithMany(c => c.Vehiculos)
                .HasForeignKey(v => v.ClienteId);
        });

        modelBuilder.Entity<OrdenServicio>(e =>
        {
            e.ToTable("OrdenesServicio");
            e.Property(o => o.Estado).HasConversion<string>().HasMaxLength(20);
            e.Property(o => o.DescripcionFalla).HasMaxLength(500).IsRequired();
            e.Property(o => o.Diagnostico).HasMaxLength(1000);
            e.Ignore(o => o.Total);
            e.HasOne(o => o.Vehiculo)
                .WithMany(v => v.Ordenes)
                .HasForeignKey(o => o.VehiculoId);
        });

        modelBuilder.Entity<DetalleOrden>(e =>
        {
            e.ToTable("DetallesOrden");
            e.Property(d => d.Tipo).HasConversion<string>().HasMaxLength(20);
            e.Property(d => d.Descripcion).HasMaxLength(200).IsRequired();
            e.Property(d => d.Cantidad).HasPrecision(10, 2);
            e.Property(d => d.PrecioUnitario).HasPrecision(12, 2);
            e.Ignore(d => d.Subtotal);
            e.HasOne(d => d.OrdenServicio)
                .WithMany(o => o.Detalles)
                .HasForeignKey(d => d.OrdenServicioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
