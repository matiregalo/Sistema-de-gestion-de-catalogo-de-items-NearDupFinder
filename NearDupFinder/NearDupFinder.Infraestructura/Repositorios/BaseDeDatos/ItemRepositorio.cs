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
                item.Validar();

                if (item.Id == 0)
                {
                    item.Id = await ObtenerSiguienteId();
                }

                await _context.Items.AddAsync(item);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException("Error al agregar el item en la base de datos.", ex);
            }
        }

        public async Task<Item?> ObtenerPorId(int id)
        {
            try
            {
                return await _context.Items
                    .Include(i => i.Catalogo)
                    .FirstOrDefaultAsync(i => i.Id == id);
            }
            catch (Exception ex)
            {
                throw new RepositorioException($"Error al obtener el item con ID {id}.", ex);
            }
        }

        public async Task<IEnumerable<Item>> ObtenerTodos()
        {
            try
            {
                return await _context.Items
                    .Include(i => i.Catalogo)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new RepositorioException("Error al obtener todos los items.", ex);
            }
        }

        public async Task Actualizar(Item item)
        {
            try
            {
                item.Validar();

                var existente = await _context.Items.FindAsync(item.Id);
                if (existente == null)
                    throw new ItemNotFoundException($"Item con ID {item.Id} no encontrado.");

                // Eliminar detecciones relacionadas antes de actualizar
                await _deteccion.EliminarDeteccionesPorItemId(item.Id);

                _context.Entry(existente).CurrentValues.SetValues(item);
                await _context.SaveChangesAsync();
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
            try
            {
                var item = await _context.Items.FindAsync(id);
                if (item == null)
                    throw new ItemNotFoundException($"Item con ID {id} no encontrado.");

                await _deteccion.EliminarDeteccionesPorItemId(id);

                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException("Error al eliminar el item de la base de datos.", ex);
            }
        }

        public async Task<bool> ExisteId(int id)
        {
            try
            {
                return await _context.Items.AnyAsync(i => i.Id == id);
            }
            catch (Exception ex)
            {
                throw new RepositorioException("Error al verificar existencia del ID.", ex);
            }
        }

        //Ver que posa con esto..ahora es autonumerico y lo pone solo EFC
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
            try
            {
                return await _context.Items.AnyAsync(i => i.Catalogo != null && i.Catalogo.Id == catalogoId);
            }
            catch (Exception ex)
            {
                throw new RepositorioException("Error al verificar existencia de items con el catálogo especificado.", ex);
            }
        }
    }
}
