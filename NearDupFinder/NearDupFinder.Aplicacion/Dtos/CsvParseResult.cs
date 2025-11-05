using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.DTOs;

namespace NearDupFinder.Aplicacion.Dtos;

public class CsvParseResult
{
    public List<ItemCsvDto> Items { get; } = new List<ItemCsvDto>();
    public List<string> Errores { get; } = new List<string>();
    public bool TieneErrores => Errores.Count > 0;
}