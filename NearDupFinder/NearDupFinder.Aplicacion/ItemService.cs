using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Aplicacion;

     public class ItemService :IItemService
   {
       private readonly IItemRepositorio _repositorio;
       private readonly IAuditoriaService _auditoriaService; 
       public ItemService(IItemRepositorio repositorio, IAuditoriaService auditoriaService)
       {
           _repositorio = repositorio;
           _auditoriaService = auditoriaService; 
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
   }

  