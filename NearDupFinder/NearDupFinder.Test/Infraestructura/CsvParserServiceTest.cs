using System.Text;
using NearDupFinder.Infraestructura.Importacion;

namespace ProyectoOb.Infraestructura
{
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
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "1,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,imagen1.jpg,12.5,6\n" +
                "2,Titulo2,Marca2,Modelo2,Descripcion2,Categoria2,Catalogo2,imagen2.jpg,14.7,5";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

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
            string csv = "";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Items.Count);
        }

        [TestMethod]
        public async Task ParseItems_DeberiaIgnorarFilasConColumnasInsuficientes()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "1,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,imagen1.jpg,10,5\n" + 
                "2,Titulo2,Marca2,Modelo2";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual(1, result.Items[0].Id);
        }

        [TestMethod]
        public async Task ParseItems_DeberiaManejarIdInvalidoComoNull()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "ABC,TituloX,MarcaX,ModeloX,DescripcionX,CategoriaX,CatalogoX,imgx.jpg,10,1";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(0, result.Items.Count);
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Id")));
        }
    }
}
