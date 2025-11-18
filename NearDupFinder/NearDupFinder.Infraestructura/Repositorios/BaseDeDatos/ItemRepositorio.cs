using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos
{
    public class ItemRepositorio : IItemRepositorio
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly IDeteccionRepositorio _deteccion;
        private readonly IClusterRepositorio _clusterRepositorio;

        public ItemRepositorio(IDbContextFactory<ApplicationDbContext> contextFactory, IDeteccionRepositorio deteccion,
            IClusterRepositorio clusterRepositorio)
        {
            _contextFactory = contextFactory;
            _deteccion = deteccion;
            _clusterRepositorio = clusterRepositorio;
        }

        public async Task Agregar(Item item)
        {
            await using var _context = _contextFactory.CreateDbContext();

            try
            {
                item.Id = 0;

                var catalogoReal = await _context.Catalogos.FindAsync(item.Catalogo.Id);
                item.Catalogo = catalogoReal;

                await _context.Items.AddAsync(item);
                await _context.SaveChangesAsync();
            }
            catch (InvalidItemException)
            {
                throw;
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
            await using var _context = _contextFactory.CreateDbContext();

            item.Validar();

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existente = await _context.Items
                    .Include(i => i.Catalogo)
                    .FirstOrDefaultAsync(i => i.Id == item.Id);
                if (existente == null)
                {
                    throw new ItemNotFoundException($"Item con ID {item.Id} no encontrado.");
                }

                await _deteccion.EliminarDeteccionesPorItemId(item.Id);

                if (item.Catalogo != null && item.Catalogo.Id > 0)
                {
                    var catalogoReal = await _context.Catalogos.FindAsync(item.Catalogo.Id);
                    if (catalogoReal != null)
                    {
                        existente.Catalogo = catalogoReal;
                    }
                }

                _context.Entry(existente).CurrentValues.SetValues(item);

                if (existente.Catalogo == null && item.Catalogo != null && item.Catalogo.Id > 0)
                {
                    var catalogoReal = await _context.Catalogos.FindAsync(item.Catalogo.Id);
                    if (catalogoReal != null)
                    {
                        existente.Catalogo = catalogoReal;
                    }
                }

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
            await using var _context = _contextFactory.CreateDbContext();

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var item = await _context.Items.FindAsync(id);

                if (item == null)
                {
                    throw new ItemNotFoundException($"Item con ID {id} no encontrado.");
                }

                var clusterDondeEsCanonico = await _clusterRepositorio.ObtenerClusterIdPorItem(id);

                if (clusterDondeEsCanonico != null)
                {
                    await _clusterRepositorio.RemoverItemDeCluster(id);
                }

                await _deteccion.EliminarDeteccionesPorItemId(id);
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException(
                    "Error al eliminar el item. Es posible que esté siendo referenciado por otras entidades.", ex);
            }
        }

        public async Task<Item?> ObtenerPorId(int id)
        {
            await using var _context = _contextFactory.CreateDbContext();

            return await _context.Items
                .Include(i => i.Catalogo)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Item>> ObtenerTodos()
        {
            await using var _context = _contextFactory.CreateDbContext();

            return await _context.Items
                .AsNoTracking()
                .Include(i => i.Catalogo)
                .ToListAsync();
        }

        public async Task<bool> ExisteId(int id)
        {
            await using var _context = _contextFactory.CreateDbContext();

            return await _context.Items.AnyAsync(i => i.Id == id);
        }

        public async Task<int> ObtenerSiguienteId()
        {
            try
            {
                await using var _context = _contextFactory.CreateDbContext();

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
            await using var _context = _contextFactory.CreateDbContext();

            return await _context.Items.AnyAsync(i => i.Catalogo != null &&
                                                      i.Catalogo.Id == catalogoId);
        }
    }
}