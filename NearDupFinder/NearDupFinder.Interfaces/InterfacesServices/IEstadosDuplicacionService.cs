using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface IEstadosDuplicacionService
{
     Task<string> ObtenerEstadoItem(ItemDto item);

}