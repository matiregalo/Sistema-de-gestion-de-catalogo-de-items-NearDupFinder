using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Aplicacion;

     public class ItemService :IItemService
   {
       private readonly IItemRepositorio _repositorio;
       private readonly IAuditoriaService _auditoriaService; 
       private readonly ICatalogoService _catalogoService; 
       private readonly ICsvParserService _csvParserService;
       private readonly IDeteccionRepositorio _deteccion;
       public ItemService(IItemRepositorio repositorio, IAuditoriaService auditoriaService, ICsvParserService csvParserService, ICatalogoService catalogoService,IDeteccionRepositorio deteccion)
       {
           _repositorio = repositorio;
           _auditoriaService = auditoriaService; 
           _csvParserService = csvParserService;
           _catalogoService=catalogoService;
           _deteccion = deteccion;
       }


       public async Task Agregar(Item item)
       {
            await _repositorio.Agregar(item);
            await EjecutarDeteccionAutomatica(item);
            
            var detalles = $@"
            Se registraron los siguientes datos para el nuevo ítem:
              - ID: {item.Id}
              - Título: {item.Titulo}
              - Descripción: {item.Descripcion}
              - Marca: {item.Marca ?? "N/A"}
              - Modelo: {item.Modelo ?? "N/A"}
              - Categoría: {item.Categoria ?? "N/A"}
              - Catálogo: {item.Catalogo?.Titulo ?? "N/A"}";

            await _auditoriaService.LogAccion(
                accion: $"Alta de item: {item.Titulo}",
                detalles: detalles.Trim()  
            );
       }

       public async Task<Item?> ObtenerPorId(int id)
       {
          return await _repositorio.ObtenerPorId(id);
       }

       public async Task<IEnumerable<Item>> ObtenerTodos()
       {
           return await _repositorio.ObtenerTodos();
       }

       public async Task Actualizar(Item item)
       {
           var itemOriginal = await _repositorio.ObtenerPorId(item.Id);

           if (itemOriginal == null)
           {
               throw new ItemNotFoundException($"Item con ID {item.Id} no encontrado.");
           }
           await _repositorio.Actualizar(item);
           await EjecutarDeteccionAutomatica(item);
           
           var detallesLog = new System.Text.StringBuilder();

           if (itemOriginal.Titulo != item.Titulo)
           {
               detallesLog.AppendLine($"  - Título cambiado de '{itemOriginal.Titulo}' a '{item.Titulo}'.");
           }
           if (itemOriginal.Descripcion != item.Descripcion)
           {
               detallesLog.AppendLine($"  - Descripción cambiada de '{itemOriginal.Descripcion}' a '{item.Descripcion}'.");
           }
           if (itemOriginal.Marca != item.Marca)
           {
               detallesLog.AppendLine($"  - Marca cambiada de '{itemOriginal.Marca ?? "N/A"}' a '{item.Marca ?? "N/A"}'.");
           }
           if (itemOriginal.Modelo != item.Modelo)
           {
               detallesLog.AppendLine($"  - Modelo cambiado de '{itemOriginal.Modelo ?? "N/A"}' a '{item.Modelo ?? "N/A"}'.");
           }
           if (itemOriginal.Categoria != item.Categoria)
           {
               detallesLog.AppendLine($"  - Categoría cambiada de '{itemOriginal.Categoria ?? "N/A"}' a '{item.Categoria ?? "N/A"}'.");
           }
           if (itemOriginal.Catalogo?.Id != item.Catalogo?.Id)
           {
               detallesLog.AppendLine($"  - Catálogo cambiado de '{itemOriginal.Catalogo?.Titulo ?? "N/A"}' a '{item.Catalogo?.Titulo ?? "N/A"}'.");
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
            var itemsParaAgregar = new List<Item>();

            // 1-Parsear el CSV
            var itemsDto = (await _csvParserService.ParseItems(streamArchivo)).ToList();

            // 2-Validar límite de ítems
            if (itemsDto.Count > 15)
            {
                resultado.Errores.Add("El archivo no puede contener más de 15 ítems.");
                return resultado;
            }

            // 3-Validar duplicados de ID en el arcvhio
            var idsEnArchivo = itemsDto.Where(i => i.Id.HasValue).Select(i => i.Id.Value);
          
            if (idsEnArchivo.Count() != idsEnArchivo.Distinct().Count())
            {
                resultado.Errores.Add("El archivo CSV contiene IDs duplicados.");
                return resultado;
            }

            //4-Validar cada ítem 
            int proximoId = -1; 
            foreach (var dto in itemsDto)
            {
             
                if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Descripcion) || string.IsNullOrWhiteSpace(dto.Catalogo))
                {
                    resultado.Errores.Add($"El ítem con título '{dto.Titulo ?? "N/A"}' tiene campos obligatorios vacíos (título, descripción, catálogo).");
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

               //5
               var catalogo =await  _catalogoService.ObtenerPorTitulo(dto.Catalogo);
              
               
               if (catalogo is null)
               {
                   var dtoCatalogo = new CrearCatalogoDto(
                       dto.Catalogo, 
                       String.Empty
                   );
                   catalogo = await _catalogoService.Crear(dtoCatalogo);
               }
               
                var nuevoItem = new Item
                {
                    Id = idFinal,
                    Titulo = dto.Titulo,
                    Marca = dto.Marca,
                    Modelo = dto.Modelo,
                    Descripcion = dto.Descripcion,
                    Categoria = dto.Categoria,
                    Catalogo = catalogo
                };
           
                nuevoItem.Validar();
                itemsParaAgregar.Add(nuevoItem);
            }
            
            // 6-Si hubo errores, no agregar nada y devolver errores
            if (resultado.Errores.Any())
            {
                resultado.Exitoso = false;
                return resultado;
            }
            
            // 7. Si todo  OK agregar los ítems al repositorio
            foreach (var item in itemsParaAgregar)
            {
                await Agregar(item);
            }
            
            resultado.Exitoso = true;
            resultado.ItemsImportados = itemsParaAgregar.Count;
            return resultado;
        }
       
       public async Task EjecutarDeteccionAutomatica(Item itemNuevo)
       {
           var stopwatch = System.Diagnostics.Stopwatch.StartNew();
           int deteccionesGeneradas = 0;

           
           var items = await _repositorio.ObtenerTodos();
           
           var itemsMismoCatalogo = items.Where(i => i.Id != itemNuevo.Id &&  i.Catalogo?.Id == itemNuevo.Catalogo?.Id
           );

           foreach (var itemExistente in itemsMismoCatalogo)
           {
               var score = CalculadoraScore.CalcularScoreEntreItems(itemNuevo, itemExistente);
               var estadoUmbral = Umbrales.Evaluar(score);

               if (estadoUmbral != "NO DUPLICADO")
               {
                   var deteccion = new Deteccion(itemNuevo, itemExistente);
                   deteccionesGeneradas++;
                   await _deteccion.AgregarDeteccion(deteccion); 
                   
                   //Si hay deteccion mido el tiempo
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
   }

  