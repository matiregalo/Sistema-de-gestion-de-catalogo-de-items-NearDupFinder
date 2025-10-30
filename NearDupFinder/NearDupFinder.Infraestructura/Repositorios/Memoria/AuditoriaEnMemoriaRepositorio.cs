using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios;

 public class AuditoriaEnMemoriaRepositorio : IAuditoriaRepositorio
{
    private readonly List<Auditoria> _logs = new List<Auditoria>();

    public Task Log(Auditoria entry)
    {
         _logs.Add(entry);
        return Task.CompletedTask;
    }

    public Task<List<Auditoria>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
         return Task.FromResult(new List<Auditoria>(_logs));
    }
}