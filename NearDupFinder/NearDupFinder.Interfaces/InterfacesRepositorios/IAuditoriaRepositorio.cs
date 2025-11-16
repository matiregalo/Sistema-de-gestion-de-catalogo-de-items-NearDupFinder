
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesRepositorios;

public interface IAuditoriaRepositorio
{
    Task Log(Auditoria entry);
    Task<List<Auditoria>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null);
}