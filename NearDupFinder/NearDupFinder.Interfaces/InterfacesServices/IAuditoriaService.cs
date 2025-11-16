using NearDupFinder.Aplicacion.Dtos;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface  IAuditoriaService
{
    Task LogAccion(string accion, string detalles = "");
    Task<List<AuditoriaDto>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null);
}