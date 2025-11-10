using System.Text;
using NearDupFinder.Infraestructura.Importacion;

namespace ProyectoOb.Infraestructura;


    [TestClass]
    public class CsvParserServiceTests
    {
        private CsvParserService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new CsvParserService();
        }

        [TestMethod]
        public async Task ParseItems_DeberiaParsearCorrectamente_UnCsvValido()
        {
            // Arr
            string csv = "id,titulo,marca,modelo,descripcion,categoria,catalogo,10,1,''\n" +
                         "1,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,12,6,''\n" +
                         "2,Titulo2,Marca2,Modelo2,Descripcion2,Categoria2,Catalogo2,14,5,''";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            // Act
            var result = await _service.ParseItems(stream);

            // Ass
            Assert.IsNotNull(result);
            var lista = result.Items;
            Assert.AreEqual(2, lista.Count);
            Assert.AreEqual(1, lista[0].Id);
            Assert.AreEqual("Titulo1", lista[0].Titulo);
            Assert.AreEqual("Marca1", lista[0].Marca);
            Assert.AreEqual("Modelo1", lista[0].Modelo);
            Assert.AreEqual("Descripcion1", lista[0].Descripcion);
            Assert.AreEqual("Categoria1", lista[0].Categoria);
            Assert.AreEqual("Catalogo1", lista[0].Catalogo);
        }

        [TestMethod]
        public async Task ParseItems_DeberiaDevolverListaVacia_SiElArchivoEstaVacio()
        {
            // Arra
            string csv = "";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            // Act
            var result = await _service.ParseItems(stream);

            var lista = result.Items;

            // Ass
            Assert.IsNotNull(result);
            Assert.AreEqual(0, lista.Count());
        }

        [TestMethod]
        public async Task ParseItems_DeberiaIgnorarFilasConColumnasInsuficientes()
        {
            // Arr
            string csv = "id,titulo,marca,modelo,descripcion,categoria,catalogo,10,1,''\n" +
                         "1,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,10,1,''\n" +
                         "2,Titulo2,Marca2";  

            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            // Act
            var result = await _service.ParseItems(stream);

            // Assert
            var lista = result.Items;
            Assert.AreEqual(1, lista.Count); 
            Assert.AreEqual(1, lista[0].Id);
        }

        [TestMethod]
        public async Task ParseItems_DeberiaManejarIdInvalidoComoNull()
        {
            // Arrange
            string csv = "id,titulo,marca,modelo,descripcion,categoria,catalogo,10,1,''\n" +
                         "ABC,TituloX,MarcaX,ModeloX,DescripcionX,CategoriaX,CatalogoX,10,1,''";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            // Act
            var result = await _service.ParseItems(stream);

            // Assert
            var lista = result.Items;
            Assert.AreEqual(1, lista.Count);
            Assert.IsNull(lista[0].Id);
            Assert.AreEqual("TituloX", lista[0].Titulo);
        }
    }
