using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Dominio.Interfaces;

public interface  IAuditoriaService
{
    void LogAccion(string usuario, string accion, string detalles = "");
    List<AuditoriaEntry> GetLogs();
}