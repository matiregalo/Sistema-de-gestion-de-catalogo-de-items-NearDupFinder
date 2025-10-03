using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.Dominio;


    [TestClass]
    public class SelectorCanonicoTests
    {
        [TestMethod]
        public void SeleccionarCanonicoItemConDescripcionMasLarga()
        {
            // Arrange
            var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
            
            var item1 = new Item
            {
                Titulo = "iPhone 13",
                Descripcion = "Smartphone Apple",
                Catalogo = catalogo
            };
            
            var item2 = new Item
            {
                Titulo = "iPhone 13",
                Descripcion = "Smartphone Apple con 128GB de almacenamiento y pantalla OLED",
                Catalogo = catalogo
            };
            
            var items = new List<Item> { item1, item2 };
            
            // Act
            var canonico = SelectorCanonico.SeleccionarCanonico(items);
            
            // Assert
            Assert.AreEqual(item2, canonico);
        }
        
        [TestMethod]
        public void SeleccionarCanonicoDescripcionesIguales()
        {
            // Arrange
            var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    
            var item1 = new Item
            {
                Titulo = "iPhone 13",
                Descripcion = "Smartphone Apple",
                Catalogo = catalogo
            };
    
            var item2 = new Item
            {
                Titulo = "iPhone 13 Pro Max 256GB",
                Descripcion = "Smartphone Apple",
                Catalogo = catalogo
            };
    
            var items = new List<Item> { item1, item2 };
    
            // Act
            var canonico = SelectorCanonico.SeleccionarCanonico(items);
    
            // Assert
            Assert.AreEqual(item2, canonico);
        }
    }
    
