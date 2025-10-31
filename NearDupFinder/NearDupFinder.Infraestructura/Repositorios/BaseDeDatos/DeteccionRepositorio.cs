using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
 
namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos
{
    public class DeteccionRepositorio : IDeteccionRepositorio
    {
        private readonly ApplicationDbContext _context;

        public DeteccionRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AgregarDeteccion(Deteccion deteccion)
        {
            try
            {
                if (deteccion.Id == 0)
                {
                    int maxId = await _context.Detecciones.MaxAsync(d => (int?)d.Id) ?? 0;
                    deteccion.Id = maxId + 1;
                }

                await _context.Detecciones.AddAsync(deteccion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException("Error al agregar la detección a la base de datos.", ex);
            }
        }

        public async Task<List<Deteccion>> ObtenerDeteccionesPendientes()
        {
            try
            {
                return await _context.Detecciones
                    .Where(d => d.Estado == "Pendiente")
                    .OrderByDescending(d => d.Score)
                    .ThenBy(d => d.IdMenor)
                    .ThenBy(d => d.IdMayor)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new RepositorioException("Error al obtener las detecciones pendientes.", ex);
            }
        }

        public async Task<Deteccion> ObtenerDeteccionPorId(int deteccionId)
        {
            try
            {
                var deteccion = await _context.Detecciones.FirstOrDefaultAsync(d => d.Id == deteccionId);

                if (deteccion == null)
                    throw new ItemNotFoundException($"No se encontró una detección con el ID {deteccionId}.");

                return deteccion;
            }
            catch (ItemNotFoundException)
            {
                throw;  
            }
            catch (Exception ex)
            {
                throw new RepositorioException($"Error al obtener la detección con ID {deteccionId}.", ex);
            }
        }

        public async Task ConfirmarDeteccion(int deteccionId)
        {
            try
            {
                var deteccion = await ObtenerDeteccionPorId(deteccionId);
                deteccion.Confirmar();

                _context.Detecciones.Update(deteccion);
                await _context.SaveChangesAsync();
            }
            catch (ItemNotFoundException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al confirmar la detección con ID {deteccionId}.", ex);
            }
        }

        public async Task DescartarDeteccion(int deteccionId)
        {
            try
            {
                var deteccion = await ObtenerDeteccionPorId(deteccionId);
                deteccion.Descartar();

                _context.Detecciones.Update(deteccion);
                await _context.SaveChangesAsync();
            }
            catch (ItemNotFoundException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al descartar la detección con ID {deteccionId}.", ex);
            }
        }

        public async Task<bool> TieneDeteccionesPendientes(int itemId)
        {
            try
            {
                return await _context.Detecciones
                    .AnyAsync(d => d.Estado == "Pendiente" &&
                                   (d.ItemAId == itemId || d.ItemBId == itemId));
            }
            catch (Exception ex)
            {
                throw new RepositorioException("Error al verificar detecciones pendientes para el item.", ex);
            }
        }

        public async Task EliminarDeteccionesPorItemId(int itemId)
        {
            try
            {
                var deteccionesAEliminar = await _context.Detecciones
                    .Where(d => d.ItemAId == itemId || d.ItemBId == itemId)
                    .ToListAsync();

                if (deteccionesAEliminar.Any())
                {
                    _context.Detecciones.RemoveRange(deteccionesAEliminar);
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al eliminar detecciones asociadas al item {itemId}.", ex);
            }
        }
    }
}
