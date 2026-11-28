using Microsoft.EntityFrameworkCore;

// Contexto de la base de datos para Entity Framework Core
public class TechStoreContext : DbContext
{
    // Entidades que representan las cinco tablas
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Venta> Ventas { get; set; }
    public DbSet<DetalleVenta> DetallesVenta { get; set; }

    // Configuracion de la conexion con SQL Server
    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;" +
            "Database=TechStoreDB_EF;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;"
        );
    }

    // Configuracion de las tablas y sus restricciones
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ==============================
        // TABLA CATEGORIA
        // ==============================
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categoria");

            // Llave primaria autoincremental
            entity.HasKey(c => c.IdCategoria);

            entity.Property(c => c.IdCategoria)
                .UseIdentityColumn();

            // Evita nombres de categorias duplicados
            entity.HasIndex(c => c.Nombre).IsUnique();

            // Configuracion del nombre
            entity.Property(c => c.Nombre)
                .HasColumnType("varchar(100)")
                .IsRequired();
        });

        // ==============================
        // TABLA PRODUCTO
        // ==============================
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Producto", tabla =>
            {
                // El precio debe ser mayor que cero
                tabla.HasCheckConstraint(
                    "CK_Producto_Precio", "Precio > 0");

                // El stock no puede ser negativo
                tabla.HasCheckConstraint(
                    "CK_Producto_Stock", "Stock >= 0");
            });

            // Llave primaria autoincremental
            entity.HasKey(p => p.IdProducto);

            entity.Property(p => p.IdProducto)
                .UseIdentityColumn();

            // Evita codigos de productos duplicados
            entity.HasIndex(p => p.Codigo).IsUnique();

            entity.Property(p => p.Codigo)
                .HasColumnType("varchar(50)")
                .IsRequired();

            entity.Property(p => p.Nombre)
                .HasColumnType("varchar(150)")
                .IsRequired();

            // Precio con dos posiciones decimales
            entity.Property(p => p.Precio)
                .HasPrecision(18, 2);

            // Relacion entre Producto y Categoria
            entity.HasOne<Categoria>()
                .WithMany()
                .HasForeignKey(p => p.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==============================
        // TABLA CLIENTE
        // ==============================
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Cliente");

            // Llave primaria autoincremental
            entity.HasKey(c => c.IdCliente);

            entity.Property(c => c.IdCliente)
                .UseIdentityColumn();

            // Evita cedulas y correos duplicados
            entity.HasIndex(c => c.Cedula).IsUnique();
            entity.HasIndex(c => c.Email).IsUnique();

            entity.Property(c => c.Cedula)
                .HasColumnType("varchar(15)")
                .IsRequired();

            entity.Property(c => c.Nombre)
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.Property(c => c.Email)
                .HasColumnType("varchar(150)")
                .IsRequired();
        });

        // ==============================
        // TABLA VENTA
        // ==============================
        modelBuilder.Entity<Venta>(entity =>
        {
            entity.ToTable("Venta");

            // Llave primaria autoincremental
            entity.HasKey(v => v.IdVenta);

            entity.Property(v => v.IdVenta)
                .UseIdentityColumn();

            // Asigna automaticamente la fecha actual
            entity.Property(v => v.Fecha)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            // Total de la venta con dos decimales
            entity.Property(v => v.Total)
                .HasPrecision(18, 2);

            // Relacion entre Venta y Cliente
            entity.HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(v => v.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==============================
        // TABLA DETALLEVENTA
        // ==============================
        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.ToTable("DetalleVenta", tabla =>
            {
                // La cantidad debe ser mayor que cero
                tabla.HasCheckConstraint(
                    "CK_DetalleVenta_Cantidad", "Cantidad > 0");
            });

            // Llave primaria autoincremental
            entity.HasKey(d => d.IdDetalle);

            entity.Property(d => d.IdDetalle)
                .UseIdentityColumn();

            // Precio unitario con dos decimales
            entity.Property(d => d.PrecioUnitario)
                .HasPrecision(18, 2);

            // Relacion entre DetalleVenta y Venta
            entity.HasOne<Venta>()
                .WithMany()
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacion entre DetalleVenta y Producto
            entity.HasOne<Producto>()
                .WithMany()
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}