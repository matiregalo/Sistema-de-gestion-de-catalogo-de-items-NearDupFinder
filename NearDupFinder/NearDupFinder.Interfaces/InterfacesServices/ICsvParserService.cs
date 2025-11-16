using NearDupFinder.Interfaces.Dtos;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface ICsvParserService
{
    Task<CsvParseResult> ParseItems(Stream streamArchivo);
}