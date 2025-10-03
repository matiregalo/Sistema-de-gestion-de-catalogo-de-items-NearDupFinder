namespace NearDupFinder.Dominio.Entidades;

public class GestorClusters
{
    private Dictionary<int, Cluster> _clusters;
    private Dictionary<int, int> _itemACluster; // itemId -> clusterId
    private int _proximoClusterId;
        
    public GestorClusters()
    {
        _clusters = new Dictionary<int, Cluster>();
        _itemACluster = new Dictionary<int, int>();
        _proximoClusterId = 1;
    }
        
    public void ConfirmarDuplicado(Item itemA, Item itemB)
    {
        if (itemA == null || itemB == null)
            throw new ArgumentException("Los items no pueden ser nulos");
            
        if (itemA.Catalogo.Id != itemB.Catalogo.Id)
            throw new ArgumentException("Los items deben pertenecer al mismo catálogo");
            
        // Caso simple: ninguno está en cluster, crear uno nuevo
        if (!PerteneceACluster(itemA) && !PerteneceACluster(itemB))
        {
            var nuevoCluster = new Cluster(new List<Item> { itemA, itemB });
            int clusterId = _proximoClusterId++;
            _clusters[clusterId] = nuevoCluster;
            _itemACluster[itemA.Id] = clusterId;
            _itemACluster[itemB.Id] = clusterId;
        }
    }
        
    public bool PerteneceACluster(Item item)
    {
        return _itemACluster.ContainsKey(item.Id);
    }
        
    public Cluster ObtenerCluster(Item item)
    {
        if (!PerteneceACluster(item))
            return null;
            
        int clusterId = _itemACluster[item.Id];
        return _clusters[clusterId];
    }
}