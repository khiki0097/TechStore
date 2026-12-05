using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TechStore.Core;

namespace TechStore.Ef;

public class TechStoreContext : DbContext
{
    public TechStoreContext(DbContextOptions<TechStoreContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetalleVentas => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Categoria>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        mb.Entity<Producto>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.Property(x => x.Sku).HasMaxLength(30).IsUnicode(false).IsRequired();
            e.Property(x => x.Precio).HasPrecision(10, 2);
            e.HasIndex(x => x.Sku).IsUnique();
            e.HasIndex(x => x.CategoriaId).HasDatabaseName("IX_Productos_Categoria");
            e.HasIndex(x => x.Nombre).HasDatabaseName("IX_Productos_Nombre");
            e.HasOne(x => x.Categoria).WithMany(c => c.Productos).HasForeignKey(x => x.CategoriaId);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Productos_Precio", "[Precio] > 0");
                t.HasCheckConstraint("CK_Productos_Stock", "[Stock] >= 0");
            });
        });

        mb.Entity<Cliente>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        mb.Entity<Venta>(e =>
        {
            e.Property(x => x.Total).HasPrecision(12, 2);
            e.HasOne<Cliente>().WithMany().HasForeignKey(x => x.ClienteId);
            e.HasMany(x => x.Detalles).WithOne().HasForeignKey(d => d.VentaId);
            e.ToTable(t => t.HasCheckConstraint("CK_Ventas_Total", "[Total] >= 0"));
        });

        mb.Entity<DetalleVenta>(e =>
        {
            e.Property(x => x.PrecioUnitario).HasPrecision(10, 2);
            e.HasOne<Producto>().WithMany().HasForeignKey(x => x.ProductoId);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Detalle_Cantidad", "[Cantidad] > 0");
                t.HasCheckConstraint("CK_Detalle_Precio", "[PrecioUnitario] > 0");
            });
        });
    }
}

/// <summary>Permite que "dotnet ef" cree migraciones sin necesitar un proyecto de arranque.</summary>
public class TechStoreContextFactory : IDesignTimeDbContextFactory<TechStoreContext>
{
    public TechStoreContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("TECHSTORE_CF_CS")
                 ?? "Server=localhost;Database=TechStoreDB_CF;Trusted_Connection=True;TrustServerCertificate=True";
        var opt = new DbContextOptionsBuilder<TechStoreContext>().UseSqlServer(cs).Options;
        return new TechStoreContext(opt);
    }
}
