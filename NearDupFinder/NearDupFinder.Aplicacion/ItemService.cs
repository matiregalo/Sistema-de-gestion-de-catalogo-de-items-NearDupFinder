using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Aplicacion;

     public class ItemService :IItemService
   {
       private readonly IItemRepositorio _repositorio;
       private readonly IAuditoriaService _auditoriaService; 
      // private readonly ICatalogoService _catalogoService; 
       private readonly ICsvParserService _csvParserService;
       public ItemService(IItemRepositorio repositorio, IAuditoriaService auditoriaService, ICsvParserService csvParserService)
       {
           _repositorio = repositorio;
           _auditoriaService = auditoriaService; 
           _csvParserService = csvParserService;
           
       }


       public async Task Agregar(Item item)
       {
            await _repositorio.Agregar(item);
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
           await _repositorio.Actualizar(item);
       }

       public async Task Eliminar(int id)
       {
           await _repositorio.Eliminar(id);
       }

       public async Task<ResultadoImportacion> ImportarItemsDesdeCsv(Stream streamArchivo)
        {
            var resultado = new ResultadoImportacion();
            var itemsParaAgregar = new List<Item>();

            // 1. Parsear el CSV
            var itemsDto = (await _csvParserService.ParseItems(streamArchivo)).ToList();

            // 2. Validar límite de ítems
            if (itemsDto.Count > 15)
            {
                resultado.Errores.Add("El archivo no puede contener más de 15 ítems.");
                return resultado;
            }

            // 3. Validar duplicados de ID dentro del propio archivo
            var idsEnArchivo = itemsDto.Where(i => i.Id.HasValue).Select(i => i.Id.Value);
          
            if (idsEnArchivo.Count() != idsEnArchivo.Distinct().Count())
            {
                resultado.Errores.Add("El archivo CSV contiene IDs duplicados.");
                return resultado;
            }

            // 4. Validar cada ítem y prepararlo para agregarlo
            int proximoId = -1; // Para obtenerlo solo una vez si es necesario
            foreach (var dto in itemsDto)
            {
                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Descripcion) || string.IsNullOrWhiteSpace(dto.Catalogo))
                {
                    resultado.Errores.Add($"El ítem con título '{dto.Titulo ?? "N/A"}' tiene campos obligatorios vacíos (título, descripción, catálogo).");
                    continue; // Pasa al siguiente ítem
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

                // Si todas las validaciones pasan, crea el objeto de dominio
                var nuevoItem = new Item
                {
                    Id = idFinal,
                    Titulo = dto.Titulo,
                    Marca = dto.Marca,
                    Modelo = dto.Modelo,
                    Descripcion = dto.Descripcion,
                    Categoria = dto.Categoria,
                    // Aquí necesitarías obtener la entidad Catalogo a partir del string dto.Catalogo
                    // Catalogo = await _catalogoRepositorio.ObtenerPorNombre(dto.Catalogo)
                };
                
                // Puedes ejecutar la validación del dominio aquí también
                nuevoItem.Validar();

                itemsParaAgregar.Add(nuevoItem);
            }
            
            // 5. Si hubo errores, no agregar nada y devolver el resultado
            if (resultado.Errores.Any())
            {
                resultado.Exitoso = false;
                return resultado;
            }
            
            // 6. Si todo está bien, agregar los ítems al repositorio
            foreach (var item in itemsParaAgregar)
            {
                await _repositorio.Agregar(item);
            }
            
            resultado.Exitoso = true;
            resultado.ItemsImportados = itemsParaAgregar.Count;
            return resultado;
        }
   }

  