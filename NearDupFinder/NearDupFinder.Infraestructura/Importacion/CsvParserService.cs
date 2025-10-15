 
using System.Collections.Generic;
using System.IO;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Interfaces;

namespace NearDupFinder.Infraestructura.Importacion
{
    public class CsvParserService : ICsvParserService
    {
        
        public async Task<IEnumerable<ItemCsvDto>> ParseItems(Stream streamArchivo)
        {
            var items = new List<ItemCsvDto>();
           
            using (var reader = new StreamReader(streamArchivo))
            {
                string? headerLine = await reader.ReadLineAsync();
                if (headerLine == null)
                {
                    return items;
                }

                string? line;
               
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    var values = line.Split(',');

                    if (values.Length >= 7)
                    {
                        var itemDto = new ItemCsvDto
                        {
                            Id = int.TryParse(values[0], out var id) ? id : (int?)null,
                            Titulo = values[1],
                            Marca = values[2],
                            Modelo = values[3],
                            Descripcion = values[4],
                            Categoria = values[5],
                            Catalogo = values[6]
                        };
                        items.Add(itemDto);
                    }
                }
            }
            return items;
        }
    }
}