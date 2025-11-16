using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using  NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Interfaces.InterfacesServices;


namespace NearDupFinder.Aplicacion.Services;

public class GestorClusters : IGestorClusters
{
    private readonly IClusterRepositorio _repositorio;  
        public GestorClusters(IClusterRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        
        public async Task ConfirmarDuplicado(Item itemA, Item itemB, int usuarioId)
        {
            
            ValidarItems(itemA, itemB);
            
            bool aEnCluster = await  PerteneceACluster(itemA);
            bool bEnCluster = await PerteneceACluster(itemB);
            
            if (!aEnCluster && !bEnCluster)
            {
                await  CrearNuevoCluster(itemA, itemB, usuarioId);
            }
            else if (aEnCluster && !bEnCluster)
            {
                await AgregarItemAClusterExistente(itemA, itemB);
            }
            else if (!aEnCluster && bEnCluster)
            {
                await AgregarItemAClusterExistente(itemB, itemA);
            }
            else
            {
                await UnirClusters(itemA, itemB);
            }
        }
        
        private void ValidarItems(Item itemA, Item itemB)
        {
            if (itemA == null || itemB == null)
                throw new ArgumentException("Los items no pueden ser nulos");
            
            if (itemA.Catalogo.Id != itemB.Catalogo.Id)
                throw new ArgumentException("Los items deben pertenecer al mismo catálogo");
        }
        
        private async Task CrearNuevoCluster(Item itemA, Item itemB, int usuarioId)
        {
            
            var nuevoCluster = new Cluster(new List<Item> { itemA, itemB }, usuarioId);
            
            await _repositorio.Agregar(nuevoCluster);  
            await _repositorio.AsignarItemACluster(itemA.Id, nuevoCluster.Id);
            await _repositorio.AsignarItemACluster(itemB.Id, nuevoCluster.Id);
            
            await RecalcularCanonico(nuevoCluster);
            await _repositorio.Actualizar(nuevoCluster);
        }
        
        private async Task AgregarItemAClusterExistente(Item itemEnCluster, Item itemNuevo)
        {
            int? clusterId =await  _repositorio.ObtenerClusterIdPorItem(itemEnCluster.Id);
            if (!clusterId.HasValue) return;
            
            var cluster = await _repositorio.ObtenerPorId(clusterId.Value);
            if (cluster == null) return;
            
            cluster.Miembros.Add(itemNuevo);
            await _repositorio.AsignarItemACluster(itemNuevo.Id, clusterId.Value);
            
            await RecalcularCanonico(cluster);
            await _repositorio.Actualizar(cluster);
        }
        
        private async Task UnirClusters(Item itemA, Item itemB)
        {
            int? clusterIdA = await _repositorio.ObtenerClusterIdPorItem(itemA.Id);
            int? clusterIdB = await _repositorio.ObtenerClusterIdPorItem(itemB.Id);
            
            if (!clusterIdA.HasValue || !clusterIdB.HasValue) 
                return;
            
            if (clusterIdA == clusterIdB) 
                return;
            
            var clusterA = await _repositorio.ObtenerPorId(clusterIdA.Value);
            var clusterB =await  _repositorio.ObtenerPorId(clusterIdB.Value);
            
            if (clusterA == null || clusterB == null) return;
            
            foreach (var miembro in clusterB.Miembros)
            {
                if (!clusterA.Miembros.Contains(miembro))
                {
                    clusterA.Miembros.Add(miembro);
                }
                await  _repositorio.AsignarItemACluster(miembro.Id, clusterIdA.Value);
            }
            
            await _repositorio.Eliminar(clusterIdB.Value);
            await RecalcularCanonico(clusterA);
            await _repositorio.Actualizar(clusterA);
        }
        
        private async Task RecalcularCanonico(Cluster cluster)
        {
            cluster.RecalcularCanonico();
            FusionadorItems.Fusionar(cluster.Canonico, cluster.Miembros);
        }
        
        public async Task ExcluirItem(Item item)
        {
            if (item == null)
                throw new ArgumentException("El item no puede ser nulo");

            var pertenece = await PerteneceACluster(item);
            
            if (!pertenece)
                return;
            
            int? clusterId =await  _repositorio.ObtenerClusterIdPorItem(item.Id);
            if (!clusterId.HasValue) return;
            
            var cluster = await _repositorio.ObtenerPorId(clusterId.Value);
            if (cluster == null) return;
            
           await  _repositorio.RemoverItemDeCluster(item.Id);
           
           cluster = await _repositorio.ObtenerPorId(clusterId.Value);
           if (cluster == null) return; 
            
            if (cluster.Miembros.Count < 2)
            {
                var miembros = cluster.Miembros.ToList();
                foreach (var miembro in miembros)
                {
                    await _repositorio.RemoverItemDeCluster(miembro.Id);
                }
                await _repositorio.Eliminar(clusterId.Value);
            }
            else
            {
                await RecalcularCanonico(cluster);
                await _repositorio.Actualizar(cluster);
            }
        }
        
        public async Task<bool> PerteneceACluster(Item item)
        {
            var pertenece = await _repositorio.ObtenerClusterIdPorItem(item.Id);
            
            return pertenece.HasValue;
        }
        
        public async Task<Cluster?> ObtenerCluster(Item item)
        {
            var clusterId = await _repositorio.ObtenerClusterIdPorItem(item.Id);
            if (!clusterId.HasValue) return null;
            
            return await _repositorio.ObtenerPorId(clusterId.Value);
        }
        
        public async Task<List<Cluster>> ObtenerTodosClusters()
        {
            return await _repositorio.ObtenerTodos();
        }
        
        public async Task<List<Cluster>> ObtenerClustersPorCatalogo(int catalogoId)
        {
            return await _repositorio.ObtenerPorCatalogo(catalogoId);
        }
        public async Task<int> ObtenerStockTotalPorCluster(int clusterId)
        {
            var cluster = await _repositorio.ObtenerPorId(clusterId);
    
            return cluster.Miembros.Sum(item => item.Stock);
        }
        
    }

