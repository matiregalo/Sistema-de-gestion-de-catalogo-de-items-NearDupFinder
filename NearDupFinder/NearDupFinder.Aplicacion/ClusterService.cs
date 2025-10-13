using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
 
namespace NearDupFinder.Aplicacion;

public class ClusterService : IClusterService
{
     private readonly GestorClusters _gestorClusters;
        private readonly IItemRepositorio _itemRepositorio;
        private readonly IAuditoriaService _auditoriaService;
        
        public ClusterService(
            GestorClusters gestorClusters,
            IItemRepositorio itemRepositorio,
            IAuditoriaService auditoriaService)
        {
            _gestorClusters = gestorClusters;
            _itemRepositorio = itemRepositorio;
            _auditoriaService = auditoriaService;
        }
        
        public async Task ConfirmarDuplicados(int itemAId, int itemBId)
        {
            var itemA = await _itemRepositorio.ObtenerPorId(itemAId); 
            var itemB = await _itemRepositorio.ObtenerPorId(itemBId); 
            
            if (itemA == null || itemB == null)
                throw new ItemNotFoundException("Uno o ambos items no existen");
            
            _gestorClusters.ConfirmarDuplicado(itemA, itemB);
            
           
        }
        
        public async Task  ExcluirItemDeCluster(int itemId)
        {
            var item = await _itemRepositorio.ObtenerPorId(itemId); 
            if (item == null)
                throw new ItemNotFoundException($"Item {itemId} no existe");
            
            _gestorClusters.ExcluirItem(item);
            
           
        }
        
        public async Task<Cluster?> ObtenerClusterPorItem(int itemId)
        {
            var item = await _itemRepositorio.ObtenerPorId(itemId); 
            if (item == null) return null;
            
            return _gestorClusters.ObtenerCluster(item);
        }
        
        public async Task<List<Cluster>> ObtenerClustersPorCatalogo(int catalogoId)
        {
            return _gestorClusters.ObtenerClustersPorCatalogo(catalogoId);
        }
        
        public async Task<List<Cluster>> ObtenerTodosClusters()
        {
            return _gestorClusters.ObtenerTodosClusters();
        }
    }

    
