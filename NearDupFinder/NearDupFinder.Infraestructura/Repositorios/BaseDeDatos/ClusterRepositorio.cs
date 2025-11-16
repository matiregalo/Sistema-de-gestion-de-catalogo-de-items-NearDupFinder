using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos
{
    public class ClusterRepositorio : IClusterRepositorio
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public ClusterRepositorio(IDbContextFactory<ApplicationDbContext> contextFactory)
        { 
            _contextFactory = contextFactory;
        } 
 
        public async Task Agregar(Cluster cluster)
        {  
            await using var _context = _contextFactory.CreateDbContext();
            
            if (cluster == null)
                throw new ArgumentNullException(nameof(cluster), "El cluster no puede ser nulo.");
            //  LOG
            Console.WriteLine($"DEBUG Agregar: cluster.CreadorId = {cluster.CreadorId}");
            Console.WriteLine($"DEBUG Agregar: cluster.CatalogoId = {cluster.CatalogoId}");

            try
            {
                _context.Entry(cluster.Canonico).State = EntityState.Unchanged;
                
                if (cluster.Miembros != null)
                {
                    foreach (var miembro in cluster.Miembros)
                    {
                        if (miembro != null)
                        {
                            _context.Entry(miembro).State = EntityState.Unchanged;
                        }
                    }
                }
               
                await _context.Clusters.AddAsync(cluster);
                // LOG
                var entry = _context.Entry(cluster);
                Console.WriteLine($"DEBUG Before Save: CreadorId = {entry.Property("CreadorId").CurrentValue}");
                
                await _context.SaveChangesAsync();   
                
                // ✅ AGREGAR ESTE LOG
                Console.WriteLine($"DEBUG After Save: cluster.CreadorId = {cluster.CreadorId}");
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException("Ocurrió un error al guardar el cluster en la base de datos.", ex);
            }
            
        }

       
        public async Task Actualizar(Cluster cluster)
        { 
            await using var _context = _contextFactory.CreateDbContext();

            if (cluster == null)
                throw new ArgumentNullException(nameof(cluster), "El cluster no puede ser nulo.");

            var clusterOriginal = await _context.Clusters
                .Include(c => c.Canonico)  // ✅ Incluir Canonico para actualizar la referencia
                .FirstOrDefaultAsync(c => c.Id == cluster.Id);

            if (clusterOriginal == null)
            {
                throw new ItemNotFoundException($"No se encontró el cluster con Id {cluster.Id} para actualizar.");
            }

            // ✅ Usar reflexión para copiar propiedades con setter privado
            var entry = _context.Entry(clusterOriginal);
            entry.CurrentValues.SetValues(cluster);

            // ✅ Copiar explícitamente las propiedades con setter privado
            entry.Property("CreadorId").CurrentValue = cluster.GetType()
                .GetProperty("CreadorId")!
                .GetValue(cluster);

            entry.Property("CatalogoId").CurrentValue = cluster.GetType()
                .GetProperty("CatalogoId")!
                .GetValue(cluster);

            // ✅ Actualizar la referencia al Canónico
            if (clusterOriginal.Canonico?.Id != cluster.Canonico?.Id)
            {
                var nuevoCanonigo = await _context.Items.FindAsync(cluster.Canonico.Id);
                if (nuevoCanonigo != null)
                {
                    entry.Reference("Canonico").CurrentValue = nuevoCanonigo;
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new RepositorioException($"Conflicto al actualizar el cluster {cluster.Id}.", ex);
            }
           
        }

     
        public async Task Eliminar(int clusterId)
        { 
            await using var _context = _contextFactory.CreateDbContext();
            
            var cluster = await _context.Clusters.FindAsync(clusterId);
            if (cluster == null)
            {
                throw new ItemNotFoundException($"No se encontró el cluster con Id {clusterId}.");
            }

            try
            {
                _context.Clusters.Remove(cluster);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al eliminar el cluster {clusterId}. Puede estar en uso.", ex);
            }
        }

      
        public async Task AsignarItemACluster(int itemId, int clusterId)
        { 
            await using var _context = _contextFactory.CreateDbContext();
            
            var cluster = await _context.Clusters
                .Include(c => c.Miembros)
                .FirstOrDefaultAsync(c => c.Id == clusterId);

            if (cluster == null)
                throw new ItemNotFoundException($"No se encontró el cluster con Id {clusterId}.");

            var item = await _context.Items.FindAsync(itemId);
            
            if (item == null)
                throw new ItemNotFoundException($"No se encontró el item con Id {itemId}.");

            if (!cluster.Miembros.Contains(item))
            {
                cluster.Miembros.Add(item);
                cluster.RecalcularCanonico();   
                
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    throw new RepositorioException($"Error al guardar la asignación del item {itemId} al cluster {clusterId}.", ex);
                }
            }
        }

      
        public async Task RemoverItemDeCluster(int itemId)
        { 
            await using var _context = _contextFactory.CreateDbContext();
            
            var cluster = await _context.Clusters
                .Include(c => c.Miembros)
                .FirstOrDefaultAsync(c => c.Miembros.Any(i => i.Id == itemId));

            if (cluster == null)
                throw new ItemNotFoundException($"No se encontró ningún cluster que contenga el item {itemId}.");

            var item = cluster.Miembros.First(i => i.Id == itemId);   
            cluster.Miembros.Remove(item);
            cluster.RecalcularCanonico();
 
            try
            {
                await _context.SaveChangesAsync(); 
            }
            catch (DbUpdateException ex)
            { 
                throw new RepositorioException($"Error al guardar la eliminación del item {itemId} de su cluster.", ex);
            }
        }

 
        public async Task<Cluster?> ObtenerPorId(int clusterId)
        { 
            await using var _context = _contextFactory.CreateDbContext();
            
            return await _context.Clusters
                .AsNoTracking() 
                .Include(c => c.Canonico)
                .Include(c => c.Miembros)
                .FirstOrDefaultAsync(c => c.Id == clusterId);
        }

       
        public async Task<List<Cluster>> ObtenerTodos()
        { 
            await using var _context = _contextFactory.CreateDbContext();
            
            return await _context.Clusters
                .AsNoTracking()
                .Include(c => c.Canonico)
                .Include(c => c.Miembros)
                .ToListAsync();
        }

      
        public async Task<List<Cluster>> ObtenerPorCatalogo(int catalogoId)
        { 
            await using var _context = _contextFactory.CreateDbContext();
            
            return await _context.Clusters
                .AsNoTracking()
                .Include(c => c.Canonico)
                .Include(c => c.Miembros)
                .Where(c => c.CatalogoId == catalogoId)
                .ToListAsync();
        }
        
        public async Task<Cluster?> ObtenerPorItemCanonicoId(int itemId)
        {
            await using var _context = _contextFactory.CreateDbContext();
            return await _context.Clusters
                .Include(c => c.Canonico)
                .Include(c => c.Miembros)
                .FirstOrDefaultAsync(c => c.Canonico.Id == itemId);
        }

     
        public async Task<int?> ObtenerClusterIdPorItem(int itemId)
        { 
            await using var _context = _contextFactory.CreateDbContext();
            
            var cluster = await _context.Clusters
                .AsNoTracking()
                .Include(c => c.Miembros)
                .FirstOrDefaultAsync(c => c.Miembros.Any(i => i.Id == itemId));

            return cluster?.Id;
        }
    }
}