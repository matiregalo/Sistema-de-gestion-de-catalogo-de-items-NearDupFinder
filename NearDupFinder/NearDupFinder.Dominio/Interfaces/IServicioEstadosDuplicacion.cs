namespace NearDupFinder.Dominio.Interfaces;

public interface IServicioEstadosDuplicacion
{
     Task<string> ObtenerEstadoItem(Item item);

}