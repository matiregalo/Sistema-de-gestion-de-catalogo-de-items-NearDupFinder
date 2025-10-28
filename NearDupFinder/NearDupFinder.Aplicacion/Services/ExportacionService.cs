using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio.Entidades;

 
 
using ClosedXML.Excel;
using System.Text;
using NearDupFinder.Aplicacion.Dtos;


namespace NearDupFinder.Aplicacion.Servicios
{
    public class ExportacionService : IExportacionService
    {
       
        public byte[] GenerarCsv(IEnumerable<AuditoriaDto> datos)
        {
            if (datos == null || !datos.Any())
            {
                return new byte[0];
            }

            var sb = new StringBuilder();
            sb.AppendLine("Fecha y Hora;Usuario;Accion;Detalles");
          
            foreach (var log in datos)
            {
                var detallesLimpios = log.Detalles?.Replace("\"", "\"\"") ?? "";
                sb.AppendLine($"{log.Timestamp.ToLocalTime():dd/MM/yyyy HH:mm:ss};{log.Usuario};{log.Accion};\"{detallesLimpios}\"");
            }
        
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

     
        public byte[] GenerarXlsx(IEnumerable<AuditoriaDto> datos)
        {
            if (datos == null || !datos.Any())
            {
                return new byte[0];
            }
            
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Auditoria");
                var currentRow = 1;
              
                worksheet.Cell(currentRow, 1).Value = "Fecha y Hora";
                worksheet.Cell(currentRow, 2).Value = "Usuario";
                worksheet.Cell(currentRow, 3).Value = "Acción";
                worksheet.Cell(currentRow, 4).Value = "Detalles";
             
                var headerRange = worksheet.Range(currentRow, 1, currentRow, 4);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
              
                foreach (var log in datos)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = log.Timestamp.ToLocalTime();
                    worksheet.Cell(currentRow, 1).Style.DateFormat.Format = "dd/mm/yyyy hh:mm:ss";
                    worksheet.Cell(currentRow, 2).Value = log.Usuario;
                    worksheet.Cell(currentRow, 3).Value = log.Accion;
                    worksheet.Cell(currentRow, 4).Value = log.Detalles;
                }
              
                worksheet.Columns().AdjustToContents();
               
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}