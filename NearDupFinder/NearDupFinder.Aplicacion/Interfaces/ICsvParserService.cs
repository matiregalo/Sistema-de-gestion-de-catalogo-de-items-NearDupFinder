using NearDupFinder.Aplicacion.Dtos;

namespace NearDupFinder.Aplicacion.Interfaces;

public interface ICsvParserService
{
    Task<IEnumerable<ItemCsvDto>> ParseItems(Stream streamArchivo);
}