using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Infraestructura;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    { 
    } 
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Auditoria> Auditorias { get; set; }
    public DbSet<Catalogo> Catalogos { get; set; }
    public DbSet<Deteccion> Detecciones { get; set; } 
    public DbSet<Item> Items { get; set; }
    public DbSet<Cluster> Clusters { get; set; }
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
    }
}