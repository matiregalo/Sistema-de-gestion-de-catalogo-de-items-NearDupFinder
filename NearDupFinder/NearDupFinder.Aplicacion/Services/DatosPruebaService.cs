
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using  NearDupFinder.Interfaces.InterfacesServices;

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
    
    private string ConvertirImagenABase64(string rutaRelativa)
    {
        var rutaAbsoluta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes", rutaRelativa);
        if (File.Exists(rutaAbsoluta))
        {
            byte[] bytes = File.ReadAllBytes(rutaAbsoluta);
            return Convert.ToBase64String(bytes);
        }
        return null;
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
    catalogos = await _catalogoService.ObtenerTodos();
    var random = new Random();
    var nuevosItems = new List<ItemDto>();

    var titulos = new[]
    {
        "Televisor LED Samsung 50 pulgadas",
        "Notebook Lenovo IdeaPad 15",
        "Cafetera Philips Espresso",
        "Auriculares Bluetooth Sony",
        "Smartwatch Amazfit Bip 3",
        "Zapatillas Nike Air Zoom",
        "Pelota de fútbol Adidas Pro",
        "Cocina Whirlpool 4 hornallas",
        "Libro El Señor de los Anillos",
        "Juguete LEGO Star Wars",
        "Monitor LG Ultrawide 29",
        "Tablet Samsung Galaxy Tab A",
        "Aspiradora Dyson V10",
        "Microondas Panasonic Inverter",
        "Mouse Logitech G Pro",
        "Teclado mecánico Redragon",
        "Bicicleta Trek Marlin 5",
        "Silla ergonómica ErgoPlus",
        "Cámara Canon EOS Rebel",
        "Parlante JBL Charge 5"
    };
 
    var mapaCatalogos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "Televisor LED Samsung 50 pulgadas", "Electrónica" },
        { "Notebook Lenovo IdeaPad 15", "Electrónica" },
        { "Cafetera Philips Espresso", "Hogar" },
        { "Auriculares Bluetooth Sony", "Electrónica" },
        { "Smartwatch Amazfit Bip 3", "Electrónica" },
        { "Zapatillas Nike Air Zoom", "Deportes" },
        { "Pelota de fútbol Adidas Pro", "Deportes" },
        { "Cocina Whirlpool 4 hornallas", "Hogar" },
        { "Libro El Señor de los Anillos", "Libros" },
        { "Juguete LEGO Star Wars", "Juguetes" },
        { "Monitor LG Ultrawide 29", "Electrónica" },
        { "Tablet Samsung Galaxy Tab A", "Electrónica" },
        { "Aspiradora Dyson V10", "Hogar" },
        { "Microondas Panasonic Inverter", "Hogar" },
        { "Mouse Logitech G Pro", "Electrónica" },
        { "Teclado mecánico Redragon", "Electrónica" },
        { "Bicicleta Trek Marlin 5", "Deportes" },
        { "Silla ergonómica ErgoPlus", "Hogar" },
        { "Cámara Canon EOS Rebel", "Electrónica" },
        { "Parlante JBL Charge 5", "Electrónica" }
    };

    
    string ObtenerNombreImagen(string titulo)
    {
        var palabrasClave = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Televisor", "televisor.jpg" },
            { "Notebook", "notebook.jpg" },
            { "Cafetera", "cafetera.jpg" },
            { "Auriculares", "auriculares.jpg" },
            { "Smartwatch", "smartwatch.jpg" },
            { "Zapatillas", "zapatillas.jpg" },
            { "Pelota", "pelota.jpg" },
            { "Cocina", "cocina.jpg" },
            { "Libro", "libro.jpg" },
            { "Juguete", "juguete.jpg" },
            { "Monitor", "monitor.jpg" },
            { "Tablet", "tablet.jpg" },
            { "Aspiradora", "aspiradora.jpg" },
            { "Microondas", "microondas.jpg" },
            { "Mouse", "mouse.jpg" },
            { "Teclado", "teclado.jpg" },
            { "Bicicleta", "bicicleta.jpg" },
            { "Silla", "silla.jpg" },
            { "Cámara", "camara.jpg" },
            { "Parlante", "parlante.jpg" }
        };

        foreach (var kvp in palabrasClave)
        {
            if (titulo.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                return kvp.Value;
        }

        return null;
    }

    
    string ConvertirImagenABase64(string nombreArchivo)
    {
        if (string.IsNullOrEmpty(nombreArchivo))
            return null;

        var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes", nombreArchivo);

        if (File.Exists(ruta))
        {
            
            var extension = Path.GetExtension(ruta).ToLowerInvariant();
            string contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };

            var bytes = File.ReadAllBytes(ruta);
            var base64 = Convert.ToBase64String(bytes);
            return $"data:{contentType};base64,{base64}";
        }

        return null;
    }


    try
    {
        for (int i = 0; i < MIN_ITEMS; i++)
        {
            var titulo = titulos[i % titulos.Length];
            var nombreCatalogo = mapaCatalogos[titulo];

          
            var catalogo = catalogos.FirstOrDefault(c => 
                c.Titulo.Equals(nombreCatalogo, StringComparison.OrdinalIgnoreCase));

            if (catalogo == null)
                throw new Exception($"No se encontró el catálogo '{nombreCatalogo}' para el ítem '{titulo}'");

            string nombreImagen = ObtenerNombreImagen(titulo);
            string imagenBase64 = ConvertirImagenABase64(nombreImagen);

            nuevosItems.Add(new ItemDto
            {
                Titulo = titulo,
                Descripcion = $"Descripción del producto {titulo}",
                Marca = $"Marca {random.Next(1, 10)}",
                Modelo = $"Modelo-{random.Next(100, 999)}",
                Categoria = $"Categoría {random.Next(1, 5)}",
                Catalogo = catalogo,
                CatalogoId = catalogo.Id,
                ImagenBase64 = imagenBase64,
                Precio = random.Next(50, 2000),
                Stock = random.Next(1, 50)
            });
        }

        foreach (var item in nuevosItems)
            await _itemService.Agregar(item);

        
        var itemsParaCluster = nuevosItems
            .OrderBy(x => random.Next())      
            .Take(MIN_CLUSTERES)              
            .ToList();
      
        foreach (var original in itemsParaCluster)
        {
            
            var catalogo = original.Catalogo;

            string tituloDuplicado = original.Titulo switch
            {
                var t when t.Contains("Samsung") => t.Replace("Samsung", "Samsng"),
                var t when t.Contains("Sony") => t.Replace("Sony", "Soni"),
                var t when t.Contains("Nike") => t + " Original",
                var t when t.Contains("LEGO") => "LEGO Set Star Wars",
                _ => original.Titulo + " (Edición Especial)"
            };

            await _itemService.Agregar(new ItemDto
            {
                Titulo = tituloDuplicado,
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

// Obtener un usuario revisor para asignar como creador del cluster
        var usuarioRevisor = usuarios.FirstOrDefault(u => u.TieneRol(RolesConstantes.REVISOR_CATALOGO));
        int usuarioId = usuarioRevisor?.Id ?? 1; // Default a 1 si no hay revisor disponible

        foreach (var deteccion in detecciones)
        {
            await _deteccionService.ConfirmarDeteccion(deteccion.Id);
            //  Pasa usuarioId
            await _clusterService.ConfirmarDuplicados(deteccion.ItemAId, deteccion.ItemBId, usuarioId);
        }
           
        #endregion
        
    }
}