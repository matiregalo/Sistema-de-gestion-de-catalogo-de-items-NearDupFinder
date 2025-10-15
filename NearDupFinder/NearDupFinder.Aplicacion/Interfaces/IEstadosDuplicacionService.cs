using NearDupFinder.Dominio;

namespace NearDupFinder.Aplicacion.Interfaces;

public interface IEstadosDuplicacionService
{
     Task<string> ObtenerEstadoItem(Item item);

}