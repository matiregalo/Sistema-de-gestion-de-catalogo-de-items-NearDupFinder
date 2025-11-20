
using NearDupFinder.Interfaces.Dtos;
using  NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace NearDupFinder.Aplicacion.Services;

   public class ItemService :IItemService
   {
       private readonly IItemRepositorio _repositorio;
       private readonly IAuditoriaService _auditoriaService;
       private readonly ICatalogoService _catalogoService;
       private readonly ICsvParserService _csvParserService;
       private readonly IDeteccionRepositorio _deteccion;
       private readonly INotificacionService _notificacionService;  
       private const int LIMITE_ITEMS_POR__ARCHIVO = 15;

       public ItemService(
           IRepositorioFactory fabrica,
           IAuditoriaService auditoriaService,
           ICsvParserService csvParserService,
           ICatalogoService catalogoService,
           IDeteccionRepositorio deteccion,
           INotificacionService notificacionService)  
       {
           _repositorio = fabrica.CrearItemRepositorio();
           _auditoriaService = auditoriaService;
           _csvParserService = csvParserService;
           _catalogoService = catalogoService;
           _deteccion = deteccion;
           _notificacionService = notificacionService;  
       }


       public async Task Agregar(ItemDto itemDto)
       {
           var item = ItemDto.ToEntity(itemDto);
           
            item.Validar();
           
            await _repositorio.Agregar(item);
            itemDto.Id = item.Id;
            await EjecutarDeteccionAutomatica(itemDto);
            
            var detalles = $@"
            Se registraron los siguientes datos para el nuevo ítem:
              - ID: {item.Id}
              - Título: {item.Titulo}
              - Descripción: {item.Descripcion}
              - Marca: {item.Marca ?? "N/A"}
              - Modelo: {item.Modelo ?? "N/A"}
              - Categoría: {item.Categoria ?? "N/A"}
              - Catálogo: {item.Catalogo?.Titulo ?? "N/A"}
              - Precio: {item.Precio.ToString() ?? "N/A"}
              - Stock: {item.Stock.ToString() ?? "N/A"}"
                ;

            await _auditoriaService.LogAccion(
                accion: $"Alta de item: {item.Titulo}",
                detalles: detalles.Trim()  
            );
       }

       public async Task<ItemDto?> ObtenerPorId(int id)
       {
           var item = await _repositorio.ObtenerPorId(id);
           var itemDto = ItemDto.FromEntity(item);
           return itemDto;
       }

       public async Task<IEnumerable<ItemDto>> ObtenerTodos()
       {
           var items = await _repositorio.ObtenerTodos();
           var itemsDto = items.Select(ItemDto.FromEntity).ToList();
           return itemsDto;
       }

       public async Task Actualizar(ItemDto itemDto)
       {
           var itemOriginal = await _repositorio.ObtenerPorId(itemDto.Id);

           if (itemOriginal == null)
           {
               throw new ItemNotFoundException($"Item con ID {itemDto.Id} no encontrado.");
           }
           
          
           
           var tituloOriginal = itemOriginal.Titulo;
           var descripcionOriginal = itemOriginal.Descripcion;
           var marcaOriginal = itemOriginal.Marca;
           var modeloOriginal = itemOriginal.Modelo;
           var categoriaOriginal = itemOriginal.Categoria;
           var catalogoIdOriginal = itemOriginal.Catalogo?.Id;
           var precioOriginal = itemOriginal.Precio;
           var stockOriginal = itemOriginal.Stock;
           var imagenBase64Original = itemOriginal.ImagenBase64;
           
           var item = ItemDto.ToEntity(itemDto);
           
           item.Validar();
           
           await _repositorio.Actualizar(item);
           
           try
           {
               await EjecutarDeteccionAutomatica(itemDto);
           }
           catch
           {
           }
           
           var detallesLog = new System.Text.StringBuilder();

           if (tituloOriginal != item.Titulo)
           {
               detallesLog.AppendLine($"  - Título cambiado de '{tituloOriginal}' a '{item.Titulo}'.");
           }
           if (descripcionOriginal != item.Descripcion)
           {
               detallesLog.AppendLine($"  - Descripción cambiada de '{descripcionOriginal}' a '{item.Descripcion}'.");
           }
           if (marcaOriginal != item.Marca)
           {
               detallesLog.AppendLine($"  - Marca cambiada de '{marcaOriginal ?? "N/A"}' a '{item.Marca ?? "N/A"}'.");
           }
           if (modeloOriginal != item.Modelo)
           {
               detallesLog.AppendLine($"  - Modelo cambiado de '{modeloOriginal ?? "N/A"}' a '{item.Modelo ?? "N/A"}'.");
           }
           if (categoriaOriginal != item.Categoria)
           {
               detallesLog.AppendLine($"  - Categoría cambiada de '{categoriaOriginal ?? "N/A"}' a '{item.Categoria ?? "N/A"}'.");
           }
           if (catalogoIdOriginal != item.Catalogo?.Id)
           {
               var tituloCatalogoOriginal = itemOriginal.Catalogo?.Titulo ?? "N/A";
               var tituloCatalogoNuevo = item.Catalogo?.Titulo ?? "N/A";
               detallesLog.AppendLine($"  - Catálogo cambiado de '{tituloCatalogoOriginal}' a '{tituloCatalogoNuevo}'.");
           } 
           
           
           if (precioOriginal != item.Precio)
           {
               detallesLog.AppendLine($"  - Precio cambiado de '{precioOriginal:C}' a '{item.Precio:C}'.");
           }

           if (stockOriginal != item.Stock)
           {
               detallesLog.AppendLine($"  - Stock cambiado de '{stockOriginal}' a '{item.Stock}'.");
           }

           if (imagenBase64Original != item.ImagenBase64)
           {
               detallesLog.AppendLine($"  - Imagen cambiada " ?? "N/A");
           }
           
           if (detallesLog.Length > 0)
           {
               await _auditoriaService.LogAccion(
                   accion: $"Edición de ítem: {item.Titulo}",
                   detalles: "Se detectaron los siguientes cambios:\n" + detallesLog.ToString()
               );
           }
           
       }
       

       public async Task Eliminar(int id)
       {
           var itemParaEliminar = await _repositorio.ObtenerPorId(id);

           if (itemParaEliminar == null)
           {
               throw new ItemNotFoundException($"Item con ID {id} no encontrado.");
           }
           
           await _repositorio.Eliminar(id);
        
           var detalles = $@"
            Se eliminó permanentemente el ítem:
              - ID: {itemParaEliminar.Id}
              - Título: {itemParaEliminar.Titulo}
              - Marca: {itemParaEliminar.Marca ?? "N/A"}
              - Catálogo: {itemParaEliminar.Catalogo?.Titulo ?? "N/A"}";
                  
           await _auditoriaService.LogAccion(
               accion: $"Baja de ítem: {itemParaEliminar.Titulo}",
               detalles: detalles.Trim()
           );
       }

      public async Task<ResultadoImportacion> ImportarItemsDesdeCsv(Stream streamArchivo)
{
    var resultado = new ResultadoImportacion();
 
    var parseResult = await _csvParserService.ParseItems(streamArchivo);

    if (parseResult.TieneErrores)
    {
        resultado.Errores.AddRange(parseResult.Errores);
        return resultado;
    }
    
    var itemsDto = parseResult.Items;

    if (itemsDto.Count > LIMITE_ITEMS_POR__ARCHIVO)
    {
        resultado.Errores.Add($"El archivo no puede contener más de {LIMITE_ITEMS_POR__ARCHIVO} ítems.");
        return resultado;
    }

    var idsEnArchivo = itemsDto.Where(i => i.Id.HasValue).Select(i => i.Id.Value);
    
    if (idsEnArchivo.Count() != idsEnArchivo.Distinct().Count())
    {
        resultado.Errores.Add("El archivo CSV contiene IDs duplicados.");
        return resultado;
    }

    int proximoId = -1;
    foreach (var dto in itemsDto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Descripcion) || string.IsNullOrWhiteSpace(dto.Catalogo))
            {
                resultado.Errores.Add($"El ítem con título '{dto.Titulo ?? "N/A"}' tiene campos obligatorios vacíos.");
                continue; 
            }

            int idFinal;
            if (dto.Id.HasValue)
            {
                idFinal = dto.Id.Value;
               
                if (await _repositorio.ExisteId(idFinal))
                {
                    resultado.Errores.Add($"El ítem con ID '{idFinal}' ya existe en el sistema.");
                    continue; 
                }
            }
            else
            {
                if (proximoId == -1)
                    proximoId = await _repositorio.ObtenerSiguienteId();
                idFinal = proximoId++;
            }

            var catalogo = await _catalogoService.ObtenerPorTitulo(dto.Catalogo);
            if (catalogo is null)
            {
                var dtoCatalogo = new CrearCatalogoDto(dto.Catalogo, String.Empty);
                catalogo = await _catalogoService.Agregar(dtoCatalogo);
            }

            if (dto.Precio <= 0)
            {
                resultado.Errores.Add($"El ítem '{dto.Titulo}' tiene un precio negativo o cero.");
                continue;
            }

            if (dto.Stock < 0)
            {
                resultado.Errores.Add($"El ítem '{dto.Titulo}' tiene un stock negativo.");
                continue;
            }
            
            string? imagenBase64 = null;
            
            if (!string.IsNullOrWhiteSpace(dto.ImagenRuta))
            {
                if (File.Exists(dto.ImagenRuta))
                {
                    try
                    {
                        byte[] imagenBytes = await File.ReadAllBytesAsync(dto.ImagenRuta);
                        
                        if (imagenBytes.Length > 5 * 1024 * 1024) 
                        {
                            resultado.Errores.Add($"La imagen '{dto.ImagenRuta}' supera el tamaño máximo permitido (5MB).");
                            continue;
                        }
                        
                        string contentType = GetContentType(dto.ImagenRuta);
                        imagenBase64 = $"data:{contentType};base64,{Convert.ToBase64String(imagenBytes)}";
                       
                    }
                    catch (Exception ex)
                    {
                        resultado.Errores.Add($"No se pudo convertir la imagen '{dto.ImagenRuta}' del ítem '{dto.Titulo}'. Detalle: {ex.Message}");
                        continue;
                    }
                }
                else
                {
                    resultado.Errores.Add($"La imagen '{dto.ImagenRuta}' para el ítem '{dto.Titulo}' no existe.");
                    continue;
                }
            }
            
            var nuevoItem = new Item
            {
                Id = idFinal,
                Titulo = dto.Titulo,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                Descripcion = dto.Descripcion,
                Categoria = dto.Categoria,
                Catalogo = catalogo,
                Precio = dto.Precio ,
                Stock = dto.Stock ,
                ImagenBase64 = imagenBase64
            };

            nuevoItem.Validar();

            var itemDto = ItemDto.FromEntity(nuevoItem);
            
            await Agregar(itemDto);
            
            resultado.ItemsImportados++; 
        }
        catch (Exception ex)
        {
            resultado.Errores.Add($"Error al procesar el ítem '{dto.Titulo ?? "N/A"}': {ex.Message}");
        }
    }
    
    resultado.Exitoso = resultado.ItemsImportados > 0;
    
    return resultado;
}
 

public async Task EjecutarDeteccionAutomatica(ItemDto itemNuevoDto)
       {
           var stopwatch = System.Diagnostics.Stopwatch.StartNew();
           int deteccionesGeneradas = 0;

           Item itemNuevo = ItemDto.ToEntity(itemNuevoDto);
           
           int catalogoId = itemNuevo.Catalogo.Id;
           var catalogo = await _catalogoService.ObtenerPorId(catalogoId);
           
           itemNuevo.Catalogo = null;
           
           var items = await ObtenerTodos();
           
           var itemsMismoCatalogo = items
               .Where(i => i.Id != itemNuevo.Id && i.Catalogo?.Id == catalogoId)
               .ToList();

           foreach (var itemExistente in itemsMismoCatalogo)
           {
               itemExistente.Catalogo = catalogo;
               itemNuevo.Catalogo =  catalogo;
            
              var itemExi = ItemDto.ToEntity(itemExistente);
               var score = CalculadoraScore.CalcularScoreEntreItems(itemNuevo, itemExi);
               var estadoUmbral = Umbrales.Evaluar(score);

               if (estadoUmbral != "NO DUPLICADO")
               {
                   var deteccion = new Deteccion(itemNuevo, itemExi); 
                   deteccionesGeneradas++;
                   await _deteccion.Agregar(deteccion); 
                   
                   stopwatch.Stop();
                   var duracion = stopwatch.Elapsed;
                
                   var detalles = $@"
                    Detección automática para el ítem '{itemNuevo.Titulo}' (ID: {itemNuevo.Id}).
                    - Pares analizados: {itemsMismoCatalogo.Count()}
                    - Detecciones generadas: {deteccionesGeneradas}
                    - Duración: {duracion.TotalMilliseconds:F2} ms";
                
                   _auditoriaService.LogAccion(
                       accion: "Ejecución de detección automática",
                       detalles: detalles.Trim()
                   );

                   
               }
           }
       }

       public async Task<bool> ExisteItemConCatalogo(int catalogoId)
       {
           return await _repositorio.ExisteItemConCatalogo(catalogoId);
       }
       
       
       private string GetContentType(string filePath) 
       {
         
           string extension = Path.GetExtension(filePath).ToLowerInvariant();
           
           return extension switch
           {
               ".jpg" => "image/jpeg",
               ".jpeg" => "image/jpeg",
               ".png" => "image/png",
               ".gif" => "image/gif",
               ".bmp" => "image/bmp",
               ".svg" => "image/svg+xml",
              
               _ => "application/octet-stream",
           };
       }
   

       public async Task ReducirStock(int itemId, int cantidad)
       {
           var item = await _repositorio.ObtenerPorId(itemId);
           if (cantidad <= 0)
               throw new ArgumentException("La cantidad debe ser mayor a cero");
           if (item.Stock < cantidad)
               throw new InvalidOperationException("Stock insuficiente");

           item.Stock -= cantidad;
           await _repositorio.Actualizar(item);

           // Verificar si se necesita notificar
           await _notificacionService.VerificarStockYNotificar(itemId);
       }
}