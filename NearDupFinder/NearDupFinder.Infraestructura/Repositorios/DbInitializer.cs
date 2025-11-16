using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Infraestructura.Repositorios;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
       try
       {
        if (await context.Usuarios.AnyAsync())
        {
            return; 
        }
        
        var usuarios = new[]
        {
            new Usuario
            {
                Email = "admin@gmail.com",
                PasswordHash = PasswordHasher.Hash("Admin@1234"),
                Nombre = "Admin",
                Apellido = "-",
                FechaNacimiento = new DateTime(1970, 01, 01),
                Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
            },
            new Usuario
            {
                Email = "user@gmail.com",
                PasswordHash = PasswordHasher.Hash("User@1234"),
                Nombre = "Usuario",
                Apellido = "Revisor",
                FechaNacimiento = new DateTime(1981, 01, 01),
                Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO, RolesConstantes.OPERARIO }
            },
            new Usuario
            {
            Email = "ope@gmail.com",
            PasswordHash = PasswordHasher.Hash("Ope@1234"),
            Nombre = "Operario",
            Apellido = "-",
            FechaNacimiento = new DateTime(2006, 04, 06),
            Roles = new List<string> { RolesConstantes.OPERARIO }
            }
        };

        await context.Usuarios.AddRangeAsync(usuarios);
        
        await context.SaveChangesAsync();
        
       }
       catch (Exception e)
       {
           Console.WriteLine(e);
           throw;
       }
    }
}