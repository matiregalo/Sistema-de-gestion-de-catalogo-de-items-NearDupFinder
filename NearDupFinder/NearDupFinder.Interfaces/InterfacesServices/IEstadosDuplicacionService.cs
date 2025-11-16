using NearDupFinder.Interfaces.Dtos;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface IEstadosDuplicacionService
{
     Task<string> ObtenerEstadoItem(ItemDto item);

}