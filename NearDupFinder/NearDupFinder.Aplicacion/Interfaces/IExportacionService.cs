using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Aplicacion.Interfaces;

public interface IExportacionService
{
    byte[] GenerarCsv(IEnumerable<AuditoriaDto> datos);
    byte[] GenerarXlsx(IEnumerable<AuditoriaDto> datos);
}