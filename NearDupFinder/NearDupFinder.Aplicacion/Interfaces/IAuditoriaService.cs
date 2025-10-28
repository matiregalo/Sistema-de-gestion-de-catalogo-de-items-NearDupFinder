using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Dominio.Interfaces;

public interface  IAuditoriaService
{
    Task LogAccion(string accion, string detalles = "");
    Task<List<AuditoriaDto>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null);
}