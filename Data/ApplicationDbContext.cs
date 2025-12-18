using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pancheria.Models;

namespace Pancheria.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario, Rol, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Producto> Producto { get; set; } = default!;
        public DbSet<Venta> Venta { get; set; } = default!;
        public DbSet<Compra> Compra { get; set; } = default!;
        public DbSet<Ingrediente> Ingrediente { get; set; } = default!;
        public DbSet<ProductoIngrediente> ProductoIngredientes { get; set; } = default!;
        public DbSet<CompraIngrediente> CompraIngredientes { get; set; } = default!;
        public DbSet<VentaProducto> VentaProductos { get; set; } = default!;   

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Nombres de tabla
            modelBuilder.Entity<Producto>().ToTable("producto");
            modelBuilder.Entity<Venta>().ToTable("venta");
            modelBuilder.Entity<Compra>().ToTable("compra");
            modelBuilder.Entity<Ingrediente>().ToTable("ingrediente");
            modelBuilder.Entity<ProductoIngrediente>().ToTable("productoIngredientes");
            modelBuilder.Entity<CompraIngrediente>().ToTable("compraIngredientes");
            modelBuilder.Entity<VentaProducto>().ToTable("ventaProductos"); // <- nuevo

            // Tipos decimales
            modelBuilder.Entity<Producto>().Property(p => p.PrecioVenta).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Venta>().Property(v => v.PrecioUnitario).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Ingrediente>().Property(i => i.PrecioCompra).HasColumnType("decimal(18,2)");

            // ---- ProductoIngrediente (PK compuesta) ----
            modelBuilder.Entity<ProductoIngrediente>(e =>
            {
                e.HasKey(pi => new { pi.IdProducto, pi.IdIngrediente });

                e.HasOne(pi => pi.Producto)
                 .WithMany(p => p.ProductoIngredientes)
                 .HasForeignKey(pi => pi.IdProducto)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(pi => pi.Ingrediente)
                 .WithMany(i => i.ProductoIngredientes)
                 .HasForeignKey(pi => pi.IdIngrediente)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---- CompraIngrediente (PK surrogate + índice único) ----
            modelBuilder.Entity<CompraIngrediente>(e =>
            {
                e.HasKey(ci => ci.Id);

                e.HasOne(ci => ci.Compra)
                 .WithMany(c => c.CompraIngredientes)
                 .HasForeignKey(ci => ci.IdCompra)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(ci => ci.Ingrediente)
                 .WithMany(i => i.CompraIngredientes)
                 .HasForeignKey(ci => ci.IdIngrediente)
                 .OnDelete(DeleteBehavior.Restrict); // evita multiple cascade paths

                e.HasIndex(ci => new { ci.IdCompra, ci.IdIngrediente }).IsUnique();
            });

            // ---- Venta → Producto/Usuario ----
            modelBuilder.Entity<Venta>(e =>
            {
                e.HasOne(v => v.Producto)
                 .WithMany(p => p.Ventas)
                 .HasForeignKey(v => v.IdProducto)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(v => v.Usuario)
                 .WithMany()
                 .HasForeignKey(v => v.UsuarioId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Compra → Usuario ----
            modelBuilder.Entity<Compra>(e =>
            {
                e.HasOne(c => c.Usuario)
                 .WithMany()
                 .HasForeignKey(c => c.UsuarioId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- VentaProducto (PK surrogate + índice único) ----
            modelBuilder.Entity<VentaProducto>(e =>
            {
                e.ToTable("ventaProductos");

                e.HasKey(vp => vp.IdVentaProducto);

                e.HasIndex(vp => new { vp.IdVenta, vp.IdProducto }).IsUnique();

                // Venta (1) -> (N) VentaProducto
                e.HasOne(vp => vp.Venta)
                 .WithMany()                         // <- cambiar a .WithMany()
                 .HasForeignKey(vp => vp.IdVenta)
                 .OnDelete(DeleteBehavior.Cascade);

                // Producto (1) -> (N) VentaProducto
                e.HasOne(vp => vp.Producto)
                 .WithMany()
                 .HasForeignKey(vp => vp.IdProducto)
                 .OnDelete(DeleteBehavior.Restrict); // evita multiple cascade paths
            });
        }
    }
}
