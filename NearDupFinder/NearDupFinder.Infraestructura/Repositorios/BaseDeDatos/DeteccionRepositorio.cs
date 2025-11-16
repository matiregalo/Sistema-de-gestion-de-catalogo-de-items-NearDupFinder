using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
 
namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos
{
    public class DeteccionRepositorio : IDeteccionRepositorio
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        
        public DeteccionRepositorio(IDbContextFactory<ApplicationDbContext> contextFactory)
        { 
            _contextFactory = contextFactory;
        } 
        
        public async Task Agregar(Deteccion deteccion)
        { 
            await using var context = _contextFactory.CreateDbContext();

            try
            { 
                await context.Detecciones.AddAsync(deteccion);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException("Error al agregar la detección a la base de datos.", ex);
            }
        }
 
        public async Task<List<Deteccion>> ObtenerPendientes()
        { 
            await using var context = _contextFactory.CreateDbContext();
            
            return await context.Detecciones
                .Where(d => d.Estado == "Pendiente")
                .AsNoTracking()  
                .OrderByDescending(d => d.Score)
                .ThenBy(d => d.ItemAId < d.ItemBId ? d.ItemAId : d.ItemBId)
                .ThenBy(d => d.ItemAId > d.ItemBId ? d.ItemAId : d.ItemBId)
                .ToListAsync();
        }

        public async Task<Deteccion> ObtenerPorId(int deteccionId)
        { 
            await using var context = _contextFactory.CreateDbContext();
            
            var deteccion = await context.Detecciones
                .FirstOrDefaultAsync(d => d.Id == deteccionId);
        
            if (deteccion == null)
                throw new ItemNotFoundException($"No se encontró una detección con el ID {deteccionId}.");

            return deteccion;
        }

        public async Task Confirmar(int deteccionId)
        { 
            await using var context = _contextFactory.CreateDbContext(); 
             
            var deteccion = await context.Detecciones
                .FirstOrDefaultAsync(d => d.Id == deteccionId);
            
            if (deteccion == null)
                throw new ItemNotFoundException($"No se encontró una detección con el ID {deteccionId}.");
          
            deteccion.Confirmar();
            
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al confirmar la detección con ID {deteccionId}.", ex);
            }
        }
       
        public async Task Descartar(int deteccionId)
        { 
            await using var context = _contextFactory.CreateDbContext();  
            var deteccion = await context.Detecciones
                .FirstOrDefaultAsync(d => d.Id == deteccionId);
            
            if (deteccion == null)
                throw new ItemNotFoundException($"No se encontró una detección con el ID {deteccionId}.");
          
            deteccion.Descartar();

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al descartar la detección con ID {deteccionId}.", ex);
            }
        }
    
        public async Task<bool> TieneDeteccionesPendientes(int itemId)
        { 
            await using var context = _contextFactory.CreateDbContext();

            return await context.Detecciones
                .AnyAsync(d => d.Estado == "Pendiente" &&
                               (d.ItemAId == itemId || d.ItemBId == itemId));
        }
    
        public async Task EliminarDeteccionesPorItemId(int itemId)
        { 
            await using var context = _contextFactory.CreateDbContext(); 
            
            var deteccionesAEliminar = await context.Detecciones
                .Where(d => d.ItemAId == itemId || d.ItemBId == itemId)
                .ToListAsync();

            if (deteccionesAEliminar.Any())
            {
                context.Detecciones.RemoveRange(deteccionesAEliminar);
               
                try
                {
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    throw new RepositorioException($"Error al eliminar detecciones asociadas al item {itemId}.", ex);
                }
            }
        }
    }
}