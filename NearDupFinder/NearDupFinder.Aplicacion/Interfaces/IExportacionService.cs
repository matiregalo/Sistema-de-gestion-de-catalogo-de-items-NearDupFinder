using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Aplicacion.Interfaces;

public interface IExportacionService
{
    byte[] GenerarCsv(IEnumerable<AuditoriaEntry> datos);
    byte[] GenerarXlsx(IEnumerable<AuditoriaEntry> datos);
}