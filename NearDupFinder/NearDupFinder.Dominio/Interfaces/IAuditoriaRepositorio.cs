using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Dominio.Interfaces;

public interface IAuditoriaRepositorio
{
    Task Log(AuditoriaEntry entry);
    Task<List<AuditoriaEntry>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null);
}