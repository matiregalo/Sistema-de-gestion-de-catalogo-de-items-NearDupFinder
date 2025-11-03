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

      
        public async Task Agregar(Deteccion deteccion)
        {
          
            try
            { 
                await _context.Detecciones.AddAsync(deteccion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException("Error al agregar la detección a la base de datos.", ex);
            }
        }
 
        public async Task<List<Deteccion>> ObtenerPendientes()
        {
           
            return await _context.Detecciones
                .Where(d => d.Estado == "Pendiente")
                .AsNoTracking()  
                .OrderByDescending(d => d.Score)
                .ThenBy(d => d.ItemAId < d.ItemBId ? d.ItemAId : d.ItemBId)
                .ThenBy(d => d.ItemAId > d.ItemBId ? d.ItemAId : d.ItemBId)
                .ToListAsync();
        }

      
        public async Task<Deteccion> ObtenerPorId(int deteccionId)
        {
            var deteccion = await _context.Detecciones.FirstOrDefaultAsync(d => d.Id == deteccionId);
        
            if (deteccion == null)
                throw new ItemNotFoundException($"No se encontró una detección con el ID {deteccionId}.");

            return deteccion;
        }

      
        public async Task Confirmar(int deteccionId)
        {
            var deteccion = await ObtenerPorId(deteccionId);
          
            deteccion.Confirmar();
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al confirmar la detección con ID {deteccionId}.", ex);
            }
        }
       
        public async Task Descartar(int deteccionId)
        {
            var deteccion = await ObtenerPorId(deteccionId);
          
            deteccion.Descartar();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al descartar la detección con ID {deteccionId}.", ex);
            }
        }
    
        public async Task<bool> TieneDeteccionesPendientes(int itemId)
        {
            return await _context.Detecciones
                .AnyAsync(d => d.Estado == "Pendiente" &&
                               (d.ItemAId == itemId || d.ItemBId == itemId));
        }
    
        public async Task EliminarDeteccionesPorItemId(int itemId)
        {
            var deteccionesAEliminar = await _context.Detecciones
                .Where(d => d.ItemAId == itemId || d.ItemBId == itemId)
                .ToListAsync();

            if (deteccionesAEliminar.Any())
            {
                _context.Detecciones.RemoveRange(deteccionesAEliminar);
               
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    throw new RepositorioException($"Error al eliminar detecciones asociadas al item {itemId}.", ex);
                }
            }
        }
    }
}