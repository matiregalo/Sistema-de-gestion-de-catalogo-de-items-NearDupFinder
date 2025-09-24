using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Servicios;

public class AuditoriaService: IAuditoriaService
{
    private readonly List<AuditoriaEntry> _logs = new List<AuditoriaEntry>();

    public void LogAccion(string usuario, string accion, string detalles="")
    {
        var entry = new AuditoriaEntry(usuario, accion, detalles);
        _logs.Add(entry);
    }

    public List<AuditoriaEntry> GetLogs()
    {
        return new List<AuditoriaEntry>(_logs);
    }
}