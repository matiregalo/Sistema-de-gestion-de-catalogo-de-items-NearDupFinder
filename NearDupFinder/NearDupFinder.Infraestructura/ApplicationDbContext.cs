using Microsoft.EntityFrameworkCore;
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
    public DbSet<AuditoriaEntry> Auditorias { get; set; }
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
 
        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1, 
                Email = "admin@gmail.com",
                PasswordHash = PasswordHasher.Hash("1234"),  
                Nombre = "Admin",
                Apellido = "",
                FechaNacimiento = new DateTime(1970, 01, 01),
                Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
            },
            new Usuario
            {
                Id = 2,  
                Email = "user@gmail.com",
                PasswordHash = PasswordHasher.Hash("1234"),  
                Nombre = "Usuario",
                Apellido = "Revisor",
                FechaNacimiento = new DateTime(1981, 01, 01),
                Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO }
            }
        );
 
        // --- FIN DEL CÓDIGO PARA SEMBRAR DATOS ---

        // Tu otra configuración, como la conversión de Roles a JSON, va aquí también.
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(e => e.Roles)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions)null)
                );
            entity.HasIndex(u => u.Email).IsUnique();
        });
    }
}