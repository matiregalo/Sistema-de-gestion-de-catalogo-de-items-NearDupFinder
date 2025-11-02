using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
 
namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos
{
    public class ItemRepositorio : IItemRepositorio
    {
        private readonly ApplicationDbContext _context;
        private readonly IDeteccionRepositorio _deteccion;

        public ItemRepositorio(ApplicationDbContext context, IDeteccionRepositorio deteccion)
        {
            _context = context;
            _deteccion = deteccion;
        }

        public async Task Agregar(Item item)
        {
            try
            {
                item.Id = 0;
                item.Validar();
                await _context.Items.AddAsync(item);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {  
                throw new RepositorioException("Ocurrió un error al intentar guardar el item en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ocurrió un error inesperado al agregar el item: {ex.Message}", ex);
            }
        }
        
        public async Task Actualizar(Item item)
{
    item.Validar();
 
    await using var transaction = await _context.Database.BeginTransactionAsync();
    
    try
    {
        var existente = await _context.Items.FindAsync(item.Id);
        if (existente == null)
        {
            throw new ItemNotFoundException($"Item con ID {item.Id} no encontrado.");
        }
        
        await _deteccion.EliminarDeteccionesPorItemId(item.Id);
      
        _context.Entry(existente).CurrentValues.SetValues(item);
        await _context.SaveChangesAsync();
      
        await transaction.CommitAsync();
    }
    catch (DbUpdateConcurrencyException ex)
    {
        throw new RepositorioException("Error de concurrencia al actualizar el item.", ex);
    }
    catch (DbUpdateException ex)
    {
        throw new RepositorioException("Error al actualizar el item en la base de datos.", ex);
    }
  
}

public async Task Eliminar(int id)
{
    await using var transaction = await _context.Database.BeginTransactionAsync();
    
    try
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null)
        {
            throw new ItemNotFoundException($"Item con ID {id} no encontrado.");
        }
       
        await _deteccion.EliminarDeteccionesPorItemId(id);
        _context.Items.Remove(item);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
    catch (DbUpdateException ex)
    {
        throw new RepositorioException("Error al eliminar el item. Es posible que esté siendo referenciado por otras entidades.", ex);
    }
}

        public async Task<Item?> ObtenerPorId(int id)
        {
         
            return await _context.Items
                .Include(i => i.Catalogo)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Item>> ObtenerTodos()
        {
            return await _context.Items
                .Include(i => i.Catalogo)
                .ToListAsync();
        }

        public async Task<bool> ExisteId(int id)
        {
            return await _context.Items.AnyAsync(i => i.Id == id);
        }

        public async Task<int> ObtenerSiguienteId()
        {
            try
            {
                int? maxId = await _context.Items.MaxAsync(i => (int?)i.Id);
                return (maxId ?? 0) + 1;
            }
            catch (Exception ex)
            {
                throw new RepositorioException("Error al calcular el siguiente ID de item.", ex);
            }
        } 

        public async Task<bool> ExisteItemConCatalogo(int catalogoId)
        {
            return await _context.Items.AnyAsync(
                i => i.Catalogo != null && 
                     i.Catalogo.Id == catalogoId);
        }
    }
}
