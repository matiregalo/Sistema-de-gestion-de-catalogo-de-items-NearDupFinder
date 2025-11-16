using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesRepositorios;


    public interface IClusterRepositorio
    {
        Task  Agregar(Cluster cluster);
        Task<Cluster?> ObtenerPorId(int clusterId);
        Task<List<Cluster>> ObtenerTodos();
        Task<List<Cluster>>  ObtenerPorCatalogo(int catalogoId);
        Task Eliminar(int clusterId);
        Task Actualizar(Cluster cluster);
        
      
        Task<int?>ObtenerClusterIdPorItem(int itemId);
        Task AsignarItemACluster(int itemId, int clusterId);
        Task RemoverItemDeCluster(int itemId);
        Task<Cluster?> ObtenerPorItemCanonicoId(int itemId);
    }
