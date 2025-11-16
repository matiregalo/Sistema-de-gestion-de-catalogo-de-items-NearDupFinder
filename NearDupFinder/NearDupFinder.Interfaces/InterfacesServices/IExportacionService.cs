using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface IExportacionService
{
    byte[] GenerarCsv(IEnumerable<AuditoriaDto> datos);
    byte[] GenerarXlsx(IEnumerable<AuditoriaDto> datos);
}