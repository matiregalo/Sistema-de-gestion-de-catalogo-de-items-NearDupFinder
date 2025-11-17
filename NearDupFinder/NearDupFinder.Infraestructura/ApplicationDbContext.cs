using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Infraestructura;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        if (Database.ProviderName != "Microsoft.EntityFrameworkCore.InMemory")
        {
        
        }
    } 
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Auditoria> Auditorias { get; set; }
    public DbSet<Catalogo> Catalogos { get; set; }
    public DbSet<Deteccion> Detecciones { get; set; } 
    public DbSet<Item> Items { get; set; }
    public DbSet<Cluster> Clusters { get; set; }
    public DbSet<Notificacion> Notificaciones { get; set; }  // NUEVO

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(e => e.Roles)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions)null)
                )
                .Metadata.SetValueComparer(
                    new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<string>>(
                        (c1, c2) => c1.SequenceEqual(c2),
                        c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                        c => c.ToList()
                    )
                );

            entity.HasIndex(u => u.Email).IsUnique();
        });

        // Configuración de Notificacion
        modelBuilder.Entity<Notificacion>(entity =>
        {
            entity.HasIndex(n => n.UsuarioId);
            entity.HasIndex(n => new { n.ItemId, n.UsuarioId, n.Leida });
        });
        // SetPrivado Usuario creador
        modelBuilder.Entity<Cluster>(entity =>
        {
            entity.Property(c => c.CreadorId)
                .Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);

            entity.Property(c => c.CatalogoId)
                .Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);
        });
        
        
         modelBuilder.Entity<Cluster>()
                    .HasOne(c => c.Canonico)
                    .WithMany()
                    .HasForeignKey(c => c.CanonicoId)
                    .OnDelete(DeleteBehavior.Restrict);
        
                modelBuilder.Entity<Item>()
                    .HasOne(i => i.Cluster)
                    .WithMany(c => c.Miembros)
                    .HasForeignKey(i => i.ClusterId)
                    .OnDelete(DeleteBehavior.SetNull); 
                
                
                modelBuilder.Entity<Deteccion>()
                    .HasOne(d => d.ItemA)
                    .WithMany()
                    .HasForeignKey(d => d.ItemAId)
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<Deteccion>()
                    .HasOne(d => d.ItemB)
                    .WithMany()
                    .HasForeignKey(d => d.ItemBId)
                    .OnDelete(DeleteBehavior.Restrict);

           
    }
}