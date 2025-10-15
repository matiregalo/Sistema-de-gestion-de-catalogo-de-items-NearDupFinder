using System.ComponentModel.DataAnnotations;
using NearDupFinder.Aplicacion.Dtos;

namespace ProyectoOb.Aplicacion.Dtos;

[TestClass]
public class CatalogoFormDtoTests
{
    [TestMethod]
        public void CrearCatalogoDto_CreaCorrectamente()
        {
            // Act
            var dto = new CrearCatalogoDto("Título Test", "Descripción Test");

            // Assert
            Assert.AreEqual("Título Test", dto.Titulo);
            Assert.AreEqual("Descripción Test", dto.Descripcion);
        }

        [TestMethod]
        public void CrearCatalogoDto_ConDescripcionNula_CreaCorrectamente()
        {
            // Act
            var dto = new CrearCatalogoDto("Título Test", null);

            // Assert
            Assert.AreEqual("Título Test", dto.Titulo);
            Assert.IsNull(dto.Descripcion);
        }

        [TestMethod]
        public void ActualizarCatalogoDto_CreaCorrectamente()
        {
            // Act
            var dto = new ActualizarCatalogoDto("Título Actualizado", "Nueva Descripción");

            // Assert
            Assert.AreEqual("Título Actualizado", dto.Titulo);
            Assert.AreEqual("Nueva Descripción", dto.Descripcion);
        }

        [TestMethod]
        public void CatalogoFormDto_ValoresPorDefecto()
        {
            // Act
            var dto = new CatalogoFormDto();

            // Assert
            Assert.AreEqual("", dto.Titulo);
            Assert.IsNull(dto.Descripcion);
        }

        [TestMethod]
        public void CatalogoFormDto_AsignacionDePropiedades()
        {
            // Arrange & Act
            var dto = new CatalogoFormDto
            {
                Titulo = "Mi Catálogo",
                Descripcion = "Mi Descripción"
            };

            // Assert
            Assert.AreEqual("Mi Catálogo", dto.Titulo);
            Assert.AreEqual("Mi Descripción", dto.Descripcion);
        }

        [TestMethod]
        public void CatalogoFormDto_ValidacionTituloRequerido()
        {
            // Arrange
            var dto = new CatalogoFormDto { Titulo = null, Descripcion = "Desc" };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            Assert.IsFalse(isValid);
            Assert.IsTrue(results.Any(r => r.ErrorMessage.Contains("título es obligatorio")));
        }

        [TestMethod]
        public void CatalogoFormDto_ValidacionTituloVacio()
        {
            // Arrange
            var dto = new CatalogoFormDto { Titulo = "", Descripcion = "Desc" };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            Assert.IsFalse(isValid);
            
        }

        [TestMethod]
        public void CatalogoFormDto_ValidacionTituloMuyLargo()
        {
            // Arrange
            var tituloLargo = new string('a', 121);
            var dto = new CatalogoFormDto { Titulo = tituloLargo };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            Assert.IsFalse(isValid);
            Assert.IsTrue(results.Any(r => r.ErrorMessage.Contains("entre 1 y 120 caracteres")));
        }

        [TestMethod]
        public void CatalogoFormDto_ValidacionDescripcionMuyLarga()
        {
            // Arrange
            var descripcionLarga = new string('a', 401);
            var dto = new CatalogoFormDto 
            { 
                Titulo = "Título válido", 
                Descripcion = descripcionLarga 
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            Assert.IsFalse(isValid);
            Assert.IsTrue(results.Any(r => r.ErrorMessage.Contains("no puede exceder 400 caracteres")));
        }

        [TestMethod]
        public void CatalogoFormDto_DatosValidos_PasaValidacion()
        {
            // Arrange
            var dto = new CatalogoFormDto
            {
                Titulo = "Catálogo Válido",
                Descripcion = "Una descripción válida de menos de 400 caracteres"
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            Assert.IsTrue(isValid);
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void CatalogoFormDto_DescripcionNula_PasaValidacion()
        {
            // Arrange
            var dto = new CatalogoFormDto
            {
                Titulo = "Catálogo Válido",
                Descripcion = null
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, context, results, true);

            // Assert
            Assert.IsTrue(isValid);
            Assert.AreEqual(0, results.Count);
        }
    }
