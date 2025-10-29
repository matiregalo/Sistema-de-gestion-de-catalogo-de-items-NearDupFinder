using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly ApplicationDbContext _context;
 
    public UsuarioRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario> Agregar(Usuario usuario)
    {
        try
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Error al guardar el usuario en la base de datos. El email ya podría existir.", ex);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Error inesperado al guardar el usuario.", ex);
        }
    }

    public async Task<Usuario> Actualizar(Usuario usuario)
    {
        var usuarioOriginal = await _context.Usuarios.FindAsync(usuario.Id);
        
        if (usuarioOriginal is null)
        {
            throw new RepositorioException($"No se encontró un usuario con el Id {usuario.Id}.", null);
        }
        
        _context.Entry(usuarioOriginal).CurrentValues.SetValues(usuario);
        
        try
        {
            await _context.SaveChangesAsync();
            return usuarioOriginal;
        }
        catch (DbUpdateConcurrencyException ex)
        {
             throw new RepositorioException("Los datos del usuario fueron modificados por otro proceso. Intente de nuevo.", ex);
        }
        catch (DbUpdateException ex)
        {
             throw new RepositorioException("Error al actualizar el usuario en la base de datos.", ex);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Error inesperado al guardar el usuario.", ex);
        }
    }

    public async Task<bool> Eliminar(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
       
        if (usuario == null)
        {
            throw new RepositorioException($"Usuario con ID {id} no encontrado", null);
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
        catch (Exception ex)
        {
            throw new RepositorioException("Error inesperado al eliminar el usuario.", ex);
        }
    }
public async Task<Usuario?> ObtenerPorEmail(string email)
    {
        try
        {
            return await _context.Usuarios
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.Email == email);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Error al obtener el usuario por email.", ex);
        }
    }

    public async Task<Usuario?> ObtenerPorId(int id)
    {
        try
        {
            return await _context.Usuarios
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.Id == id);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Error al obtener el usuario por ID.", ex);
        }
    }

    public async Task<IEnumerable<Usuario>> ObtenerTodos()
    {
        try
        {
            return await _context.Usuarios.AsNoTracking().ToListAsync();
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Error al obtener la lista de usuarios.", ex);
        }
    }

    public async Task<IEnumerable<Usuario>> ObtenerPorRol(string rol)
    {
        try
        {
            return await _context.Usuarios
                                 .AsNoTracking()
                                 .Where(x => x.TieneRol(rol))
                                 .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new RepositorioException($"Error al obtener usuarios con el rol '{rol}'.", ex);
        }
    }

    public async Task<bool> ExisteEmail(string email)
    {
        try
        {
            return await _context.Usuarios.AnyAsync(u => u.Email == email);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Error al verificar la existencia del email.", ex);
        }
    }

    public async Task<bool> ExisteEmailExcluyendoId(string email, int idExcluir)
    {
        try
        {
            return await _context.Usuarios.AnyAsync(u => u.Email == email && u.Id != idExcluir);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Error al verificar si el email ya existe (excluyendo ID).", ex);
        }
    }
}