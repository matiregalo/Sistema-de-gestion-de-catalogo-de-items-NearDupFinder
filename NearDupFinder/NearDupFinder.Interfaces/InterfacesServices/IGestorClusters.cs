namespace NearDupFinder.Interfaces.InterfacesServices;

using NearDupFinder.Dominio.Entidades;

public interface IGestorClusters
{
    Task ConfirmarDuplicado(Item itemA, Item itemB, int usuarioId);
    Task ExcluirItem(Item item);
    Task<bool> PerteneceACluster(Item item);
    Task<Cluster?> ObtenerCluster(Item item);
    Task<List<Cluster>> ObtenerTodosClusters();
    Task<List<Cluster>> ObtenerClustersPorCatalogo(int catalogoId);
    Task<int> ObtenerStockTotalPorCluster(int clusterId);
}