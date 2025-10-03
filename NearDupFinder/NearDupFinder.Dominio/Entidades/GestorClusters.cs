namespace NearDupFinder.Dominio.Entidades;

public class GestorClusters
{
    private Dictionary<int, Cluster> _clusters;
    private Dictionary<int, int> _itemACluster; 
    private int _proximoClusterId;
        
    public GestorClusters()
    {
        _clusters = new Dictionary<int, Cluster>();
        _itemACluster = new Dictionary<int, int>();
        _proximoClusterId = 1;
    }
        
    public void ConfirmarDuplicado(Item itemA, Item itemB)
    {
        ValidarItems(itemA, itemB);
    
        bool aEnCluster = PerteneceACluster(itemA);
        bool bEnCluster = PerteneceACluster(itemB);
    
        if (!aEnCluster && !bEnCluster)
        {
            CrearNuevoCluster(itemA, itemB);
        }
        else if (aEnCluster && !bEnCluster)
        {
            AgregarItemAClusterExistente(itemA, itemB);
        }
        else if (!aEnCluster && bEnCluster)
        {
            AgregarItemAClusterExistente(itemB, itemA);
        }
        else
        {
            UnirClusters(itemA, itemB);
        }
    }
    private void ValidarItems(Item itemA, Item itemB)
    {
        if (itemA == null || itemB == null)
            throw new ArgumentException("Los items no pueden ser nulos");
    
        if (itemA.Catalogo.Id != itemB.Catalogo.Id)
            throw new ArgumentException("Los items deben pertenecer al mismo catalogo");
    }
    private void CrearNuevoCluster(Item itemA, Item itemB)
    {
        var nuevoCluster = new Cluster(new List<Item> { itemA, itemB });
        int clusterId = _proximoClusterId++;
        _clusters[clusterId] = nuevoCluster;
        _itemACluster[itemA.Id] = clusterId;
        _itemACluster[itemB.Id] = clusterId;
        
        RecalcularCanonico(nuevoCluster);
    }
    private void AgregarItemAClusterExistente(Item itemEnCluster, Item itemNuevo)
    {
        int clusterId = _itemACluster[itemEnCluster.Id];
        var cluster = _clusters[clusterId];
        cluster.Miembros.Add(itemNuevo);
        _itemACluster[itemNuevo.Id] = clusterId;
        RecalcularCanonico(cluster);
    }
    private void UnirClusters(Item itemA, Item itemB)
    {
        int clusterIdA = _itemACluster[itemA.Id];
        int clusterIdB = _itemACluster[itemB.Id];
    
        if (clusterIdA == clusterIdB)
            return; // Ya estan en el mismo cluster
    
        var clusterA = _clusters[clusterIdA];
        var clusterB = _clusters[clusterIdB];
    
        // Agregar todos los miembros de B a A
        foreach (var miembro in clusterB.Miembros)
        {
            if (!clusterA.Miembros.Contains(miembro))
            {
                clusterA.Miembros.Add(miembro);
            }
            _itemACluster[miembro.Id] = clusterIdA;
        }
    
        _clusters.Remove(clusterIdB);
        RecalcularCanonico(clusterA);
    }

    private void RecalcularCanonico(Cluster cluster)
    {
        cluster.RecalcularCanonico(); 
        FusionadorItems.Fusionar(cluster.Canonico, cluster.Miembros);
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
    public void ExcluirItem(Item item)
    {
        if (item == null)
            throw new ArgumentException("El item no puede ser nulo");
    
        if (!PerteneceACluster(item))
            return; // No está en ningun cluster
    
        int clusterId = _itemACluster[item.Id];
        var cluster = _clusters[clusterId];
    
        // Remover item del cluster
        cluster.Miembros.Remove(item);
        _itemACluster.Remove(item.Id);
    
        // Si el cluster queda con menos de 2 items, hay que eliminarlo
        if (cluster.Miembros.Count < 2)
        {
            foreach (var miembro in cluster.Miembros)
            {
                _itemACluster.Remove(miembro.Id);
            }
            _clusters.Remove(clusterId);
        }
        else
        {
            // Recalcular canonico si el cluster sigue siendo valido
            RecalcularCanonico(cluster);
        }
    }
    public List<Cluster> ObtenerTodosClusters()
    {
        return _clusters.Values.ToList();
    }

    public List<Cluster> ObtenerClustersPorCatalogo(int catalogoId)
    {
        return _clusters.Values
            .Where(c => c.CatalogoId == catalogoId)
            .ToList();
    }
    
}