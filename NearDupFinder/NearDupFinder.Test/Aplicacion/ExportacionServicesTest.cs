using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Interfaces.Dtos;
using System.Text;
using ClosedXML.Excel;

namespace NearDupFinder.Test.Aplicacion;

[TestClass]
public class ExportacionServicesTest
{
    private ExportacionService _service;

    [TestInitialize]
    public void Setup()
    {
        _service = new ExportacionService();
    }

    #region Pruebas GenerarCsv

    [TestMethod]
    public void GenerarCsv_ConDatosNull_RetornaArrayVacio()
    {
        // Act
        var resultado = _service.GenerarCsv(null);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Length);
    }

    [TestMethod]
    public void GenerarCsv_ConListaVacia_RetornaArrayVacio()
    {
        // Arrange
        var datos = new List<AuditoriaDto>();

        // Act
        var resultado = _service.GenerarCsv(datos);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Length);
    }

    [TestMethod]
    public void GenerarCsv_ConUnRegistro_GeneraFormatoCorrecto()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "test@test.com",
                Accion = "CREATE",
                Detalles = "Item creado"
            }
        };

        // Act
        var resultado = _service.GenerarCsv(datos);
        var contenido = Encoding.UTF8.GetString(resultado);
        var lineas = contenido.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

        // Assert
        Assert.IsTrue(contenido.Length > 0);
        Assert.IsTrue(lineas[0].Contains("Fecha y Hora;Usuario;Accion;Detalles"));
        Assert.IsTrue(lineas[1].Contains("test@test.com"));
        Assert.IsTrue(lineas[1].Contains("CREATE"));
        Assert.IsTrue(lineas[1].Contains("Item creado"));
    }

    [TestMethod]
    public void GenerarCsv_ConComillasEnDetalles_EscapaCorrectamente()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "admin@test.com",
                Accion = "UPDATE",
                Detalles = "Item \"especial\" modificado"
            }
        };

        // Act
        var resultado = _service.GenerarCsv(datos);
        var contenido = Encoding.UTF8.GetString(resultado);

        // Assert
        Assert.IsTrue(contenido.Contains("\"Item \"\"especial\"\" modificado\""));
    }

    [TestMethod]
    public void GenerarCsv_ConDetallesNull_NoLanzaExcepcion()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "user@test.com",
                Accion = "DELETE",
                Detalles = null
            }
        };

        // Act
        var resultado = _service.GenerarCsv(datos);
        var contenido = Encoding.UTF8.GetString(resultado);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.IsTrue(contenido.Contains("user@test.com"));
        Assert.IsTrue(contenido.Contains("DELETE"));
    }

    [TestMethod]
    public void GenerarCsv_ConMultiplesRegistros_GeneraTodasLasLineas()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "user1@test.com",
                Accion = "CREATE",
                Detalles = "Detalle 1"
            },
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 16, 11, 45, 0, DateTimeKind.Utc),
                Usuario = "user2@test.com",
                Accion = "UPDATE",
                Detalles = "Detalle 2"
            },
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 17, 14, 20, 0, DateTimeKind.Utc),
                Usuario = "user3@test.com",
                Accion = "DELETE",
                Detalles = "Detalle 3"
            }
        };

        // Act
        var resultado = _service.GenerarCsv(datos);
        var contenido = Encoding.UTF8.GetString(resultado);
        var lineas = contenido.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

        // Assert
        Assert.AreEqual(4, lineas.Length); // 1 encabezado + 3 registros
        Assert.IsTrue(contenido.Contains("user1@test.com"));
        Assert.IsTrue(contenido.Contains("user2@test.com"));
        Assert.IsTrue(contenido.Contains("user3@test.com"));
    }

    [TestMethod]
    public void GenerarCsv_ConCaracteresEspeciales_UsaUTF8()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "josé@test.com",
                Accion = "CREACIÓN",
                Detalles = "Año nuevo: ñoño con tildes áéíóú"
            }
        };

        // Act
        var resultado = _service.GenerarCsv(datos);
        var contenido = Encoding.UTF8.GetString(resultado);

        // Assert
        Assert.IsTrue(contenido.Contains("josé@test.com"));
        Assert.IsTrue(contenido.Contains("CREACIÓN"));
        Assert.IsTrue(contenido.Contains("ñoño"));
        Assert.IsTrue(contenido.Contains("áéíóú"));
    }

    [TestMethod]
    public void GenerarCsv_VerificaFormatoFecha()
    {
        // Arrange
        var timestamp = new DateTime(2025, 11, 18, 14, 30, 45, DateTimeKind.Utc);
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = timestamp,
                Usuario = "test@test.com",
                Accion = "TEST",
                Detalles = "Prueba"
            }
        };

        // Act
        var resultado = _service.GenerarCsv(datos);
        var contenido = Encoding.UTF8.GetString(resultado);

        // Assert
        // fecha  formato dd/MM/yyyy HH:mm:ss 
        var fechaLocal = timestamp.ToLocalTime();
        Assert.IsTrue(contenido.Contains(fechaLocal.ToString("dd/MM/yyyy HH:mm:ss")));
    }

    #endregion

    #region Pruebas GenerarXlsx

    [TestMethod]
    public void GenerarXlsx_ConDatosNull_RetornaArrayVacio()
    {
        // Act
        var resultado = _service.GenerarXlsx(null);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Length);
    }

    [TestMethod]
    public void GenerarXlsx_ConListaVacia_RetornaArrayVacio()
    {
        // Arrange
        var datos = new List<AuditoriaDto>();

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Length);
    }

    [TestMethod]
    public void GenerarXlsx_ConUnRegistro_GeneraArchivoValido()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "test@test.com",
                Accion = "CREATE",
                Detalles = "Item creado"
            }
        };

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        Assert.IsTrue(resultado.Length > 0);

        using (var stream = new MemoryStream(resultado))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = workbook.Worksheet(1);
            Assert.AreEqual("Auditoria", worksheet.Name);

            Assert.AreEqual("test@test.com", worksheet.Cell(2, 2).GetString());
            Assert.AreEqual("CREATE", worksheet.Cell(2, 3).GetString());
            Assert.AreEqual("Item creado", worksheet.Cell(2, 4).GetString());
        }
    }

    [TestMethod]
    public void GenerarXlsx_VerificaEncabezados()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = DateTime.UtcNow,
                Usuario = "test@test.com",
                Accion = "TEST",
                Detalles = "Test"
            }
        };

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        using (var stream = new MemoryStream(resultado))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = workbook.Worksheet(1);

            Assert.AreEqual("Fecha y Hora", worksheet.Cell(1, 1).GetString());
            Assert.AreEqual("Usuario", worksheet.Cell(1, 2).GetString());
            Assert.AreEqual("Acción", worksheet.Cell(1, 3).GetString());
            Assert.AreEqual("Detalles", worksheet.Cell(1, 4).GetString());
        }
    }

    [TestMethod]
    public void GenerarXlsx_VerificaEstiloEncabezados()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = DateTime.UtcNow,
                Usuario = "test@test.com",
                Accion = "TEST",
                Detalles = "Test"
            }
        };

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        using (var stream = new MemoryStream(resultado))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = workbook.Worksheet(1);

            // encabezados  en negrita
            Assert.IsTrue(worksheet.Cell(1, 1).Style.Font.Bold);
            Assert.IsTrue(worksheet.Cell(1, 2).Style.Font.Bold);

            // color de fondo gris
            var backgroundColor = worksheet.Cell(1, 1).Style.Fill.BackgroundColor;
            Assert.AreEqual(XLColor.LightGray, backgroundColor);
        }
    }

    [TestMethod]
    public void GenerarXlsx_ConMultiplesRegistros_ContieneTodasLasFilas()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "user1@test.com",
                Accion = "CREATE",
                Detalles = "Detalle 1"
            },
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 16, 11, 45, 0, DateTimeKind.Utc),
                Usuario = "user2@test.com",
                Accion = "UPDATE",
                Detalles = "Detalle 2"
            },
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 17, 14, 20, 0, DateTimeKind.Utc),
                Usuario = "user3@test.com",
                Accion = "DELETE",
                Detalles = "Detalle 3"
            }
        };

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        using (var stream = new MemoryStream(resultado))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = workbook.Worksheet(1);

            // 4 filas (1 encabezado + 3 registros)
            Assert.AreEqual("user1@test.com", worksheet.Cell(2, 2).GetString());
            Assert.AreEqual("user2@test.com", worksheet.Cell(3, 2).GetString());
            Assert.AreEqual("user3@test.com", worksheet.Cell(4, 2).GetString());

            Assert.AreEqual("CREATE", worksheet.Cell(2, 3).GetString());
            Assert.AreEqual("UPDATE", worksheet.Cell(3, 3).GetString());
            Assert.AreEqual("DELETE", worksheet.Cell(4, 3).GetString());
        }
    }

    [TestMethod]
    public void GenerarXlsx_VerificaFormatoFecha()
    {
        // Arrange
        var timestamp = new DateTime(2025, 11, 18, 14, 30, 45, DateTimeKind.Utc);
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = timestamp,
                Usuario = "test@test.com",
                Accion = "TEST",
                Detalles = "Prueba"
            }
        };

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        using (var stream = new MemoryStream(resultado))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = workbook.Worksheet(1);

            var fechaCelda = worksheet.Cell(2, 1).GetDateTime();
            var fechaLocal = timestamp.ToLocalTime();

            Assert.AreEqual(fechaLocal.Date, fechaCelda.Date);
            Assert.AreEqual(fechaLocal.Hour, fechaCelda.Hour);
            Assert.AreEqual(fechaLocal.Minute, fechaCelda.Minute);
        }
    }

    [TestMethod]
    public void GenerarXlsx_ConCaracteresEspeciales_MantieneDatos()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "josé@test.com",
                Accion = "CREACIÓN",
                Detalles = "Año nuevo: ñoño con tildes áéíóú"
            }
        };

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        using (var stream = new MemoryStream(resultado))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = workbook.Worksheet(1);

            Assert.AreEqual("josé@test.com", worksheet.Cell(2, 2).GetString());
            Assert.AreEqual("CREACIÓN", worksheet.Cell(2, 3).GetString());
            Assert.IsTrue(worksheet.Cell(2, 4).GetString().Contains("ñoño"));
            Assert.IsTrue(worksheet.Cell(2, 4).GetString().Contains("áéíóú"));
        }
    }

    [TestMethod]
    public void GenerarXlsx_ConDetallesNull_NoLanzaExcepcion()
    {
        // Arrange
        var datos = new List<AuditoriaDto>
        {
            new AuditoriaDto
            {
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Usuario = "user@test.com",
                Accion = "DELETE",
                Detalles = null
            }
        };

        // Act
        var resultado = _service.GenerarXlsx(datos);

        // Assert
        using (var stream = new MemoryStream(resultado))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = workbook.Worksheet(1);

            Assert.AreEqual("user@test.com", worksheet.Cell(2, 2).GetString());
            Assert.AreEqual("DELETE", worksheet.Cell(2, 3).GetString());
        }
    }

    #endregion
}