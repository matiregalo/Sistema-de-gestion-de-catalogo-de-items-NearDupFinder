using System.Text;
using NearDupFinder.Aplicacion.Services;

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

        [TestMethod]
        public async Task ParseItems_CabeceraIncorrecta_DebeRetornarError()
        {
            string csv =
                "Nombre,Apellido,Email\n" +
                "Juan,Perez,juan@test.com";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(0, result.Items.Count);
            Assert.IsTrue(result.Errores.Any(e => e.Contains("cabecera")));
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Se esperaba")));
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Se recibió")));
        }

        [TestMethod]
        public async Task ParseItems_DeberiaIgnorarLineasVacias()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "1,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,imagen1.jpg,10,5\n" +
                "\n" +
                "   \n" +
                "2,Titulo2,Marca2,Modelo2,Descripcion2,Categoria2,Catalogo2,imagen2.jpg,20,10";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(2, result.Items.Count);
            Assert.AreEqual(1, result.Items[0].Id);
            Assert.AreEqual(2, result.Items[1].Id);
        }

        [TestMethod]
        public async Task ParseItems_IdVacio_DeberiaAsignarCero()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                ",TituloX,MarcaX,ModeloX,DescripcionX,CategoriaX,CatalogoX,imgx.jpg,15.5,3";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual(0, result.Items[0].Id);
            Assert.AreEqual("TituloX", result.Items[0].Titulo);
        }

        [TestMethod]
        public async Task ParseItems_PrecioInvalido_DebeRegistrarError()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "1,TituloX,MarcaX,ModeloX,DescripcionX,CategoriaX,CatalogoX,imgx.jpg,INVALIDO,5";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(0, result.Items.Count);
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Precio")));
            Assert.IsTrue(result.Errores.Any(e => e.Contains("INVALIDO")));
        }

        [TestMethod]
        public async Task ParseItems_StockInvalido_DebeRegistrarError()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "1,TituloX,MarcaX,ModeloX,DescripcionX,CategoriaX,CatalogoX,imgx.jpg,10.5,ABC";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(0, result.Items.Count);
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Stock")));
            Assert.IsTrue(result.Errores.Any(e => e.Contains("ABC")));
        }

        [TestMethod]
        public async Task ParseItems_MultipleErroresEnDiferentesLineas_DebeRegistrarTodos()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "ABC,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,imagen1.jpg,10,5\n" +
                "2,Titulo2,Marca2,Modelo2,Descripcion2,Categoria2,Catalogo2,imagen2.jpg,PRECIO_MAL,5\n" +
                "3,Titulo3,Marca3,Modelo3,Descripcion3,Categoria3,Catalogo3,imagen3.jpg,10,STOCK_MAL";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(0, result.Items.Count);
            Assert.AreEqual(3, result.Errores.Count);
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Línea 2") && e.Contains("Id")));
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Línea 3") && e.Contains("Precio")));
            Assert.IsTrue(result.Errores.Any(e => e.Contains("Línea 4") && e.Contains("Stock")));
        }

        [TestMethod]
        public async Task ParseItems_CabeceraConComillas_DeberiaLimpiarYParsearCorrectamente()
        {
            string csv =
                "\"Id\",\"Titulo\",\"Marca\",\"Modelo\",\"Descripcion\",\"Categoria\",\"Catalogo\",\"ImagenRuta\",\"Precio\",\"Stock\"\n" +
                "1,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,imagen1.jpg,12.5,6";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual(0, result.Errores.Count);
        }

        [TestMethod]
        public async Task ParseItems_ValoresConEspacios_DebeLimpiarCorrectamente()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "  1  ,  Titulo1  ,  Marca1  ,  Modelo1  ,  Descripcion1  ,  Categoria1  ,  Catalogo1  ,  imagen1.jpg  ,  10.5  ,  5  ";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual(1, result.Items[0].Id);
            Assert.AreEqual("Titulo1", result.Items[0].Titulo);
            Assert.AreEqual("Marca1", result.Items[0].Marca);
        }

        [TestMethod]
        public async Task ParseItems_PrecioConFormatoDecimal_DebeParsearCorrectamente()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "1,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,imagen1.jpg,12.99,5\n" +
                "2,Titulo2,Marca2,Modelo2,Descripcion2,Categoria2,Catalogo2,imagen2.jpg,1250.50,10";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(2, result.Items.Count);
            Assert.AreEqual(12.99m, result.Items[0].Precio);
            Assert.AreEqual(1250.50m, result.Items[1].Precio);
        }

        [TestMethod]
        public async Task ParseItems_LineaValidaDespuesDeInvalida_DebeAgregarSoloLaValida()
        {
            string csv =
                "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,ImagenRuta,Precio,Stock\n" +
                "ABC,Titulo1,Marca1,Modelo1,Descripcion1,Categoria1,Catalogo1,imagen1.jpg,10,5\n" +
                "2,Titulo2,Marca2,Modelo2,Descripcion2,Categoria2,Catalogo2,imagen2.jpg,20,10";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            var result = await _service.ParseItems(stream);

            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual(2, result.Items[0].Id);
            Assert.AreEqual(1, result.Errores.Count);
        }
    }
}
