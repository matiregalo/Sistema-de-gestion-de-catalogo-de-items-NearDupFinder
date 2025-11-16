using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface IClusterService
{
    Task ConfirmarDuplicados(int itemAId, int itemBId, int usuarioId);
    Task ExcluirItemDeCluster(int itemId);
    Task<Cluster?> ObtenerClusterPorItem(int itemId);
    Task<List<Cluster>> ObtenerClustersPorCatalogo(int catalogoId);
    Task<List<Cluster>> ObtenerTodosClusters();
    Task<string?> ObtenerTituloCatalogoPorId(int catalogoId);
    Task FusionarMiembros(int miembroId, int canonicoId);
    Task<int> ObtenerStockTotalPorCluster(int clusterId);
    Task ActualizarCanonico(int canonicoId, string? imagenBase64, decimal precio, int stockMinimo);
    
}