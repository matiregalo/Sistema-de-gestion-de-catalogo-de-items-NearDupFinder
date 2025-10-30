using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Dominio.Interfaces;

public interface IAuditoriaRepositorio
{
    Task Log(Auditoria entry);
    Task<List<Auditoria>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null);
}