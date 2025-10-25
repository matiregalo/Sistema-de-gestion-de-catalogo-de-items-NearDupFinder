using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Infraestructura;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    } 
    
    public DbSet<Usuario> Usuarios { get; set; }
}