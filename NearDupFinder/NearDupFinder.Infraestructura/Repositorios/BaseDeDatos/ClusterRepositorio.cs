using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos
{
    public class ClusterRepositorio : IClusterRepositorio
    {
        private readonly ApplicationDbContext _context;
     
        public ClusterRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public void GuardarCluster(Cluster cluster)
        {
            if (cluster == null)
                throw new ArgumentNullException(nameof(cluster), "El cluster no puede ser nulo.");

            try
            {
                _context.Clusters.Add(cluster);
                _context.SaveChanges();   
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException("Ocurrió un error al guardar el cluster en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Cluster? ObtenerClusterPorId(int clusterId)
        {
            try
            {
                return _context.Clusters
                    .Include(c => c.Canonico)
                    .Include(c => c.Miembros)
                    .FirstOrDefault(c => c.Id == clusterId);
            }
            catch (Exception ex)
            {
                throw new RepositorioException($"Error al obtener el cluster con Id {clusterId}.", ex);
            }
        }

        public List<Cluster> ObtenerTodosClusters()
        {
            try
            {
                return _context.Clusters
                    .Include(c => c.Canonico)
                    .Include(c => c.Miembros)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new RepositorioException("Error al obtener todos los clusters.", ex);
            }
        }

        public List<Cluster> ObtenerClustersPorCatalogo(int catalogoId)
        {
            try
            {
                return _context.Clusters
                    .Include(c => c.Canonico)
                    .Include(c => c.Miembros)
                    .Where(c => c.CatalogoId == catalogoId)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new RepositorioException($"Error al obtener clusters del catálogo {catalogoId}.", ex);
            }
        }

        public void EliminarCluster(int clusterId)
        {
            try
            {
                var cluster = _context.Clusters.Find(clusterId);
                if (cluster == null)
                {
                    throw new ItemNotFoundException($"No se encontró el cluster con Id {clusterId}.");
                }

                _context.Clusters.Remove(cluster);
                _context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositorioException($"Error al eliminar el cluster {clusterId}.", ex);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ActualizarCluster(Cluster cluster)
        {
            if (cluster == null)
                throw new ArgumentNullException(nameof(cluster), "El cluster no puede ser nulo.");

            try
            {
                _context.Clusters.Update(cluster);
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new RepositorioException($"Conflicto al actualizar el cluster {cluster.Id}.", ex);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int? ObtenerClusterIdPorItem(int itemId)
        {
            try
            {
                var cluster = _context.Clusters
                    .Include(c => c.Miembros)
                    .FirstOrDefault(c => c.Miembros.Any(i => i.Id == itemId));

                return cluster?.Id;
            }
            catch (Exception ex)
            {
                throw new RepositorioException($"Error al obtener el cluster que contiene el item {itemId}.", ex);
            }
        }

        public void AsignarItemACluster(int itemId, int clusterId)
        {
            try
            {
                var cluster = _context.Clusters
                    .Include(c => c.Miembros)
                    .FirstOrDefault(c => c.Id == clusterId);

                var item = _context.Items.Find(itemId);

                if (cluster == null)
                    throw new ItemNotFoundException($"No se encontró el cluster con Id {clusterId}.");

                if (item == null)
                    throw new ItemNotFoundException($"No se encontró el item con Id {itemId}.");

                if (!cluster.Miembros.Contains(item))
                {
                    cluster.Miembros.Add(item);
                    cluster.RecalcularCanonico();
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new RepositorioException($"Error al asignar el item {itemId} al cluster {clusterId}.", ex);
            }
        }

        public void RemoverItemDeCluster(int itemId)
        {
            try
            {
                var cluster = _context.Clusters
                    .Include(c => c.Miembros)
                    .FirstOrDefault(c => c.Miembros.Any(i => i.Id == itemId));

                if (cluster == null)
                    throw new ItemNotFoundException($"No se encontró ningún cluster que contenga el item {itemId}.");

                var item = cluster.Miembros.First(i => i.Id == itemId);
                cluster.Miembros.Remove(item);
                cluster.RecalcularCanonico();

                _context.SaveChanges(); 
            }
            catch (Exception ex)
            { 
                throw new RepositorioException($"Error al remover el item {itemId} de su cluster.", ex);
            }
        }
    }
}
