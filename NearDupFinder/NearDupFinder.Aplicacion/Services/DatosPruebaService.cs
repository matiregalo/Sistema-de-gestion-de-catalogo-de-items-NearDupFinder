using DocumentFormat.OpenXml.Spreadsheet;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.DTOs;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Aplicacion.Services;

public class DatosPruebaService:IDatosPruebaService
{
    /*      
         • 5 catálogos
         • 5 usuarios operarios
         • 3 usuarios revisores de catalogo (al menos uno con notificaciones)
          • 1 administrador
          • 10 entradas de auditorías
           • 20 ítems (al menos 10 pertenecientes a algún clúster
           
         • 6 clústeres
        
         
        
        
      */
    
    private const int MIN_CATALOGOS = 5;
    private const int MIN_CLUSTERES = 6;
    private const int MIN_ITEMS = 20;
    private const int MIN_OPERARIOS = 5;
    private const int MIN_REVISORES = 3;
    private const int MIN_AUDITORIAS = 10;
    
    private readonly ICatalogoService _catalogoService;
    private readonly IClusterService _clusterService;
    private readonly IItemService _itemService;
    private readonly IUsuarioService _usuarioService;
    private readonly IAuditoriaService _auditoriaService;
    private readonly IDeteccionService _deteccionService;
    
    
    public DatosPruebaService(
        ICatalogoService catalogoService,
        IClusterService clusterService,
        IItemService itemService,
        IUsuarioService usuarioService,
        IAuditoriaService auditoriaService,
        IDeteccionService deteccionService)
    {
        _catalogoService = catalogoService;
        _clusterService = clusterService;
        _itemService = itemService;
        _usuarioService = usuarioService;
        _auditoriaService = auditoriaService;
        _deteccionService = deteccionService;
    }

    private List<Catalogo> catalogos;
    private List<Cluster> clusters;
    private List<ItemDto> items;
    private List<UsuarioDto> usuarios;
    private List<AuditoriaDto> auditorias;
    public async Task<bool> HayDatosCargadosAsync()
    {
        try
        {
            catalogos = await _catalogoService.ObtenerTodos();
            clusters = await _clusterService.ObtenerTodosClusters();
            items = (await _itemService.ObtenerTodos()).ToList();
            usuarios = (await _usuarioService.ObtenerTodos()).ToList();
            auditorias = (await _auditoriaService.GetLogs()).ToList();
            
            return catalogos.Count >= MIN_CATALOGOS
                   && clusters.Count >= MIN_CLUSTERES
                   && items.Count >= MIN_ITEMS
                   && usuarios.Count(u => u.TieneRol(RolesConstantes.OPERARIO)) >= MIN_OPERARIOS
                   && usuarios.Count(u => u.TieneRol(RolesConstantes.REVISOR_CATALOGO)) >= MIN_REVISORES
                   && auditorias.Count >= MIN_AUDITORIAS;
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener existencia de datos de prueba cargados", ex);
        }
    }
    

    public async Task CargarDatosDePruebaAsync()
    { 
        #region CATALOGOS

        if (catalogos.Count < MIN_CATALOGOS)
        {
            try
            {
                var catalogosData = new List<CrearCatalogoDto>
                {
                    new("Electrónica", "Productos electrónicos de consumo") ,
                    new("Hogar", "Artículos para el hogar y cocina") ,
                    new("Deportes", "Equipamiento y ropa deportiva") ,
                    new("Libros", "Libros de todas las categorías") ,
                    new("Juguetes", "Juguetes y juegos para todas las edades")
                };
 
                for (int i = 0; i < catalogosData.Count ; i++)
                {
                    var existeCatalogo= await _catalogoService.ObtenerPorTitulo(catalogosData[i].Titulo);
                    
                    if( existeCatalogo == null)
                        await _catalogoService.Agregar(catalogosData[i]); 
                }
               
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al cargar datos de prueba CATALOGOS", ex);
            }
        }
        
        #endregion   
        
        #region OPERARIO 

        if (usuarios.Count(u => u.TieneRol(RolesConstantes.OPERARIO)) < MIN_OPERARIOS)
        {
            try
            {
                for (int i = 0; i < MIN_OPERARIOS; i++)
                {
                    var operario = await _usuarioService.ObtenerPorEmail($"operario{i}@gmail.com"); 
                   
                    if(operario==null)
                    {
                        await _usuarioService.Agregar(new UsuarioDto
                        {
                            Email = $"operario{i}@gmail.com",
                            Password = "Operario@1234",
                            ConfirmarPassword = "Operario@1234",
                            Nombre = $"Operario {i}",
                            Apellido = "Prueba",
                            FechaNacimiento = new DateTime(1990, 1, 1).AddYears(i),
                            Roles = new List<string> { RolesConstantes.OPERARIO }
                        });
                    }
                } 
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al cargar datos de prueba OPERARIO", ex);
            }
        }
        
        #endregion   
        
        #region REVISORES
 
        if (usuarios.Count(u => u.TieneRol(RolesConstantes.REVISOR_CATALOGO)) < MIN_REVISORES)
        {
            try
            {
                for (int i = 0; i < MIN_REVISORES; i++)
                {
                    var revisor = await _usuarioService.ObtenerPorEmail($"revisor{i}@gmail.com"); 
                   
                    if(revisor==null)
                    {
                        await _usuarioService.Agregar(new UsuarioDto
                        {
                            Email = $"revisor{i}@gmail.com",
                            Password = "Revisor@1234",
                            ConfirmarPassword = "Revisor@1234",
                            Nombre = $"Revisor {i}",
                            Apellido = "Prueba",
                            FechaNacimiento = new DateTime(1990, 1, 1).AddYears(i),
                            Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO }
                        });
                    }
                } 
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al cargar datos de prueba REVISORES", ex);
            }
        }
        
        #endregion   
        
        #region ITEMS 

        if (items.Count() < MIN_ITEMS)
        {
            var random = new Random();
            var nuevosItems = new List<ItemDto>();
            
            try
            {
                for (int i = 0; i < MIN_ITEMS; i++)
                {
                    var catalogo = catalogos[random.Next(catalogos.Count)];

                    nuevosItems.Add(new ItemDto
                    {
                        Titulo = $"Item {i + 1}",
                        Descripcion = $"Descripción {i + 1}",
                        Marca = $"Marca {i + 1}",
                        Modelo = $"Modelo {i + 1}",
                        Categoria = $"Categoría {i + 1}",
                        Catalogo = catalogo,
                        CatalogoId = catalogo.Id,
                        ImagenBase64 = null,
                        Precio = 100 + i,
                        Stock = 10 + i
                      }); 
                } 
                
                foreach (var item in nuevosItems)
                {
                    await _itemService.Agregar(item);
                }
                
                //Duplicados
                for (int i = 0; i < MIN_CLUSTERES; i++)
                {
                    var original = nuevosItems[random.Next(nuevosItems.Count)];
                    var catalogo = original.Catalogo;

                    await _itemService.Agregar(new ItemDto
                    {
                        Titulo = original.Titulo,  
                        Descripcion = original.Descripcion,
                        Marca = original.Marca,
                        Modelo = original.Modelo,
                        Categoria = original.Categoria,
                        Catalogo = catalogo,
                        CatalogoId = catalogo.Id,
                        ImagenBase64 = original.ImagenBase64,
                        Precio = original.Precio,
                        Stock = original.Stock
                    });
                }
                
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al cargar datos de prueba ITEMS", ex);
            }
        }
        
        
        #endregion   
        
        
        #region CLUSTER

        var detecciones = await _deteccionService.ObtenerDeteccionesPendientes();

        foreach (var deteccion in detecciones)
        {
            await _deteccionService.ConfirmarDeteccion(deteccion.Id);
            await _clusterService.ConfirmarDuplicados(deteccion.ItemAId, deteccion.ItemBId);
        }
           
        #endregion
        
    }
}