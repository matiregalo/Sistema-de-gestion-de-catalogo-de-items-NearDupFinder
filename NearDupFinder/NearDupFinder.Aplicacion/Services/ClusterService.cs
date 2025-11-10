using System.Text.Json;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
 
namespace NearDupFinder.Aplicacion.Services;

public class ClusterService : IClusterService
{
        private readonly GestorClusters _gestorClusters;
        private readonly IItemRepositorio _itemRepositorio;
        private readonly IAuditoriaService _auditoriaService;
        private readonly ICatalogoService _catalogoService; 
        
        
        public ClusterService(
            GestorClusters gestorClusters,
            IRepositorioFactory fabrica,
            IAuditoriaService auditoriaService,
                ICatalogoService catalogoService)
        {
            _gestorClusters = gestorClusters;
            _itemRepositorio = fabrica.CrearItemRepositorio();
            _auditoriaService = auditoriaService;
            _catalogoService = catalogoService; 
        }
        
      
        
        public async Task ConfirmarDuplicados(int itemAId, int itemBId, int usuarioId)
        {
            var itemA = await _itemRepositorio.ObtenerPorId(itemAId); 
            var itemB = await _itemRepositorio.ObtenerPorId(itemBId); 
            
            if (itemA == null || itemB == null)
                throw new ItemNotFoundException("Uno o ambos items no existen");
            
            await _gestorClusters.ConfirmarDuplicado(itemA, itemB, usuarioId);
            
           
            await  _auditoriaService.LogAccion(
                "Confirmar Duplicado",
                $"Items {itemAId} y {itemBId} confirmados como duplicados por usuario {usuarioId}"
                
           );
        }
        
        public async Task  ExcluirItemDeCluster(int itemId)
        {
            var item = await _itemRepositorio.ObtenerPorId(itemId); // <-- CAMBIO
            if (item == null)
                throw new ItemNotFoundException($"Item {itemId} no existe");
            
            _gestorClusters.ExcluirItem(item);
            
              await _auditoriaService.LogAccion(
                "Excluir De Cluster",
                 $"Item {itemId} excluido de su cluster" 
            );
        }
        
        public async Task<Cluster?> ObtenerClusterPorItem(int itemId)
        {
            var item = await _itemRepositorio.ObtenerPorId(itemId); // <-- CAMBIO
            if (item == null) return null;
            
            return await _gestorClusters.ObtenerCluster(item);
        }
        
        public async Task<List<Cluster>> ObtenerClustersPorCatalogo(int catalogoId)
        {
            return await _gestorClusters.ObtenerClustersPorCatalogo(catalogoId);
        }
        
        public async Task<List<Cluster>> ObtenerTodosClusters()
        {
            return await _gestorClusters.ObtenerTodosClusters();
        }
        public async Task<string?> ObtenerTituloCatalogoPorId(int catalogoId)
        {
            return await _catalogoService.ObtenerTituloCatalogoPorId(catalogoId);
        }
        
        public async Task FusionarMiembros(int miembroId, int canonicoId)
            {
                var miembro = await _itemRepositorio.ObtenerPorId(miembroId);
                var canonico = await _itemRepositorio.ObtenerPorId(canonicoId);
                
        
                if (miembro == null || canonico == null)
                    throw new ItemNotFoundException("Uno o ambos items no existen");
            
                if (miembro.Id == canonico.Id)
                    throw new InvalidOperationException("No se puede fusionar un item consigo mismo");
            
                FusionadorItems.Fusionar(canonico, new List<Item> { miembro });
        
                var clusterMiembro =await  _gestorClusters.ObtenerCluster(miembro);
                if (clusterMiembro != null)
                {
                    await _gestorClusters.ExcluirItem(miembro);
                }
        
                await _itemRepositorio.Eliminar(miembroId);
                
                var detallesLog = new { 
                    Mensaje = $"Se fusionó el item '{miembro.Titulo}' en '{canonico.Titulo}'.",
                    MiembroFusionadoId = miembroId, 
                    CanonicoDestinoId = canonicoId,
                    NombreMiembro = miembro.Titulo,
                    NombreCanonico = canonico.Titulo
                };

                string detallesJson = JsonSerializer.Serialize(detallesLog);

              
                await _auditoriaService.LogAccion("FusionarMiembros", detallesJson); 
                
            }
            public async Task<int> ObtenerStockTotalPorCluster(int clusterId)
            {
                var stockTotal = await _gestorClusters.ObtenerStockTotalPorCluster(clusterId);
    
                return stockTotal;
            }

            public async Task ActualizarCanonico(int canonicoId, string? imagenBase64, decimal precio, int stockMinimo)
            {
                var clusters = await _gestorClusters.ObtenerTodosClusters();
                var cluster = clusters.FirstOrDefault(c => c.Canonico?.Id == canonicoId);
                cluster.ActualizarCanonico(imagenBase64, precio, stockMinimo);
                var canonico = await _itemRepositorio.ObtenerPorId(canonicoId);
                canonico.ImagenBase64 = imagenBase64;
                canonico.Precio = precio;
                canonico.StockMinimo = stockMinimo;
                await _itemRepositorio.Actualizar(canonico);

            }

        
        }
    

    
