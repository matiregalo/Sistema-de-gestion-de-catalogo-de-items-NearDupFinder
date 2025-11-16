using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
 
namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

public class CatalogoRepositorio : ICatalogoRepositorio
{
 
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
 
    public CatalogoRepositorio(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }
 
    public async Task Agregar(Catalogo catalogo)
    { 
        if (catalogo == null)
            throw new ArgumentNullException(nameof(catalogo));
        
        try
        {
            await using var _context = _contextFactory.CreateDbContext();
            await _context.Catalogos.AddAsync(catalogo);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) 
        {
            throw new RepositorioException("No se pudo guardar el catálogo. Posiblemente el título ya existe.", ex);
        }
    }

 
    public async Task Actualizar(Catalogo catalogo)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        
        var catalogoOriginal = await _context.Catalogos.FindAsync(catalogo.Id);
      
        if (catalogoOriginal == null)
        {
            throw new ItemNotFoundException($"No se encontró el catálogo con ID {catalogo.Id} para actualizar.");
        }
      
        _context.Entry(catalogoOriginal).CurrentValues.SetValues(catalogo);
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex) 
        {
            throw new RepositorioException("El catálogo fue modificado por otra persona. Por favor, recargue los datos e intente de nuevo.", ex);
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Ocurrió un error al actualizar el catálogo. Posiblemente el título ya existe.", ex);
        }
    }
    

    public async Task Eliminar(int id)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        
        var catalogo = await _context.Catalogos.FindAsync(id);
       
        if (catalogo == null)
        {
            throw new ItemNotFoundException($"No se encontró el catálogo con ID {id} para eliminar.");
        }
        
        try
        {
            _context.Catalogos.Remove(catalogo);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Ocurrió un error al eliminar el catálogo. Puede que esté en uso.", ex);
        }
    }


    public async Task<List<Catalogo>> ObtenerTodos()
    { 
        await using var _context = _contextFactory.CreateDbContext();
        return await _context.Catalogos.AsNoTracking().ToListAsync();
    }

    public async Task<Catalogo?> ObtenerPorId(int id)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        return await _context.Catalogos.FindAsync(id);
    }

    public async Task<Catalogo?> ObtenerPorTitulo(string titulo)
    { 
        await using var _context = _contextFactory.CreateDbContext();
        return await _context.Catalogos
            .AsNoTracking() 
            .FirstOrDefaultAsync(c => c.Titulo == titulo);
    }
}