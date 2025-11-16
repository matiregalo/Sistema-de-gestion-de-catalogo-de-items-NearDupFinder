using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;  
using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    public UsuarioRepositorio(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<Usuario> Agregar(Usuario usuario)
    { 
        try
        {
            await using var _context = _contextFactory.CreateDbContext();
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Error al guardar el usuario. Es posible que el email ya exista.", ex);
        }
       
    }

    public async Task<Usuario> Actualizar(Usuario usuario)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        var usuarioOriginal = await _context.Usuarios.FindAsync(usuario.Id);
        
        if (usuarioOriginal is null)
        {
            throw new ItemNotFoundException($"No se encontró un usuario con el Id {usuario.Id}.");
        }
        
        _context.Entry(usuarioOriginal).CurrentValues.SetValues(usuario);
        
        try
        {
            await _context.SaveChangesAsync();
            return usuarioOriginal;
        }
        catch (DbUpdateConcurrencyException ex)
        {
             throw new RepositorioException("Error de concurrencia. Los datos del usuario fueron modificados por otro proceso.", ex);
        }
        catch (DbUpdateException ex)
        {
             throw new RepositorioException("Error al actualizar el usuario en la base de datos.", ex);
        }
    }

    public async Task<bool> Eliminar(int id)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        var usuario = await _context.Usuarios.FindAsync(id);
       
        if (usuario == null)
        {
            throw new ItemNotFoundException($"Usuario con ID {id} no encontrado. No se puede eliminar.");
        }

        _context.Usuarios.Remove(usuario);
        
        try
        {
            return await _context.SaveChangesAsync() > 0;
        }
        catch (DbUpdateException ex)
        {
              throw new RepositorioException("Error al eliminar el usuario. Es posible que tenga datos relacionados.", ex);
        }
    }

   

    public async Task<Usuario?> ObtenerPorEmail(string email)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        return await _context.Usuarios
                             .AsNoTracking()
                             .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<Usuario?> ObtenerPorId(int id)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        
        return await _context.Usuarios
                             .AsNoTracking()
                             .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<Usuario>> ObtenerTodos()
    {  
        await using var _context = _contextFactory.CreateDbContext();
        var listaUsuarios= _context.Usuarios.AsNoTracking();
        return await listaUsuarios.ToListAsync();
    }

    public async Task<IEnumerable<Usuario>> ObtenerPorRol(string rol)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        
        return await _context.Usuarios .AsNoTracking()
            .Where(u => u.Roles.Contains(rol))
            .ToListAsync();
    }

    public async Task<bool> ExisteEmail(string email)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        return await _context.Usuarios.AnyAsync(u => u.Email == email);
    }

    public async Task<bool> ExisteEmailExcluyendoId(string email, int idExcluir)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        return await _context.Usuarios.AnyAsync(u => u.Email == email && u.Id != idExcluir);
    }
}