using NearDupFinder.Aplicacion.Dtos;

namespace NearDupFinder.Aplicacion.Interfaces;

public interface ICsvParserService
{
    Task<CsvParseResult> ParseItems(Stream streamArchivo);
}