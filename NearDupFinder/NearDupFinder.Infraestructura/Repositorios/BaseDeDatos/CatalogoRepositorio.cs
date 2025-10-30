using Microsoft.EntityFrameworkCore;
 
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
 
namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

public class CatalogoRepositorio : ICatalogoRepositorio
{
    private readonly ApplicationDbContext _context;
 
    public CatalogoRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddCatalogo(Catalogo catalogo)
    {
        if (catalogo == null)
            throw new ArgumentNullException(nameof(catalogo));
        
        try
        {
            await _context.Catalogos.AddAsync(catalogo);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) 
        {
            throw new RepositorioException("No se pudo guardar el catálogo. Posiblemente el título ya existe.", ex);
        }
    }
    
    public async Task Update(Catalogo catalogo)
    {
        try
        {
            _context.Catalogos.Update(catalogo);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex) 
        {
            throw new RepositorioException("El catálogo fue modificado por otra persona. Por favor, recargue los datos e intente de nuevo.", ex);
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Ocurrió un error al actualizar el catálogo en la base de datos.", ex);
        }
    }

    public async Task Remove(Catalogo catalogo)
    {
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

    public async Task<List<Catalogo>> GetAll()
    {
        return await _context.Catalogos.ToListAsync();
    }

    public async Task<Catalogo?> GetById(int id)
    {
        return await _context.Catalogos.FindAsync(id);
    }

    public async Task<Catalogo?> ObtenerPorTitulo(string titulo)
    {
        return await _context.Catalogos.FirstOrDefaultAsync(c => c.Titulo == titulo);
    }
}