using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.DTOs;
using NearDupFinder.Aplicacion.Interfaces;

namespace NearDupFinder.Infraestructura.Importacion
{
    public class CsvParserService : ICsvParserService
    {
        public async Task<CsvParseResult> ParseItems(Stream streamArchivo)
        {
            var resultado = new CsvParseResult(); 
            
            const string cabecera =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock";
            const int columnas = 10;

            if (streamArchivo.CanSeek)
                streamArchivo.Position = 0;

            using (var reader = new StreamReader(streamArchivo))
            {
                string? lineaCabecera = await reader.ReadLineAsync();

                if (lineaCabecera == null)
                {
                    resultado.Errores.Add("El archivo está vacío.");
                    return resultado;
                }

                var cabeceraLimpia = lineaCabecera.Trim().Replace("\"", "");

                if (cabeceraLimpia.ToLower() != cabecera.ToLower())
                {
                    resultado.Errores.Add("La cabecera del archivo CSV es incorrecta o no coincide.");
                    resultado.Errores.Add($"Se esperaba: {cabecera}");
                    resultado.Errores.Add($"Se recibió:   {cabeceraLimpia}");
                    return resultado;
                }

                string? linea;
                int numeroLinea = 2;

                while ((linea = await reader.ReadLineAsync()) != null)
                {
                    if (string.IsNullOrWhiteSpace(linea))
                    {
                        numeroLinea++;
                        continue;
                    }

                    var valores = linea.Split(',');

                    if (valores.Length != columnas)
                    {
                        resultado.Errores.Add(
                            $"Línea {numeroLinea}: Número incorrecto de columnas. Se esperaban {columnas} pero se encontraron {valores.Length}.");
                        numeroLinea++;
                        continue;
                    }

                    var itemDto = new ItemCsvDto();
                    bool lineaValida = true;

                    try
                    {
                        string Limpiar(string s) => s.Trim().Trim('"');

                        var idStr = Limpiar(valores[0]);
                        if (string.IsNullOrEmpty(idStr))
                        {
                            itemDto.Id = 0;
                        }
                        else if (int.TryParse(idStr, out var id))
                        {
                            itemDto.Id = id;
                        }
                        else
                        {
                            lineaValida = false;
                            resultado.Errores.Add(
                                $"Línea {numeroLinea}: El 'Id' ('{idStr}') no es un número entero válido.");
                        }

                        itemDto.Titulo = Limpiar(valores[1]);
                        itemDto.Marca = Limpiar(valores[2]);
                        itemDto.Modelo = Limpiar(valores[3]);
                        itemDto.Descripcion = Limpiar(valores[4]);
                        itemDto.Categoria = Limpiar(valores[5]);
                        itemDto.Catalogo = Limpiar(valores[6]);
                        itemDto.ImagenRuta = Limpiar(valores[7]);

                        var precioStr = Limpiar(valores[8]);
                        if (decimal.TryParse(precioStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var precio))
                        {
                            itemDto.Precio = precio;
                        }
                        else
                        {
                            lineaValida = false;
                            resultado.Errores.Add(
                                $"Línea {numeroLinea}: El 'Precio' ('{precioStr}') no es un número decimal válido.");
                        }


                        var stockStr = Limpiar(valores[9]);
                        if (int.TryParse(stockStr, out var stock))
                        {
                            itemDto.Stock = stock;
                        }
                        else
                        {
                            lineaValida = false;
                            resultado.Errores.Add(
                                $"Línea {numeroLinea}: El 'Stock' ('{stockStr}') no es un número entero válido.");
                        }


                        if (lineaValida)
                        {
                            resultado.Items.Add(itemDto);
                        }
                    }
                    catch (Exception ex)
                    {
                        lineaValida = false;
                        resultado.Errores.Add(
                            $"Línea {numeroLinea}: Error inesperado al procesar. Detalles: {ex.Message}");
                    }

                    numeroLinea++;
                }
            }

            return resultado;
        }
    }
}