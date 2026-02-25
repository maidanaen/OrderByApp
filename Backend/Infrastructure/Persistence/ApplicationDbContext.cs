using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Entities; // Referencia a tu capa Domain

namespace Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Mesa> Mesas => Set<Mesa>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<PedidoDetalle> PedidosDetalle { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Domain.Entities.Producto>()
            .Property(p => p.Precio)
            .HasColumnType("decimal(18,2)");
    }
}
