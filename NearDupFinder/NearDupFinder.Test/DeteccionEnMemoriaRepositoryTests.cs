using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Infraestructura.Repositorios;

namespace ProyectoOb;

[TestClass]
public class DeteccionEnMemoriaRepositoryTests
{
    private Catalogo catalogoTest;

    private Item ItemA()
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Marca = "Marca test",
            Modelo = "Modelo test",
            Catalogo = catalogoTest
        };
    }

    private Item ItemB()
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Marca = "Marca test",
            Modelo = "Modelo test",
            Catalogo = catalogoTest
        };
    }

    [TestMethod]
    public void crearDeteccion()
    {
        DeteccionEnMemoriaRepository deteccionEnMemoriaRepository = new DeteccionEnMemoriaRepository();
        Deteccion deteccion = new Deteccion(ItemA(), ItemB());
        deteccionEnMemoriaRepository.AgregarDeteccion(deteccion);
        var lista = deteccionEnMemoriaRepository.ObtenerDeteccionesPendientes();

        Assert.AreEqual(1, deteccionEnMemoriaRepository.ObtenerDeteccionesPendientes().Count);
        Assert.AreEqual(deteccion, lista[0]);
    }

    [TestMethod]
    public void obtenerDeteccionPorId_devuelveLaDeteccion()
    {
        DeteccionEnMemoriaRepository deteccionEnMemoriaRepository = new DeteccionEnMemoriaRepository();
        Deteccion deteccion = new Deteccion(ItemA(), ItemB());
        deteccionEnMemoriaRepository.AgregarDeteccion(deteccion);
        Assert.AreEqual(deteccion, deteccionEnMemoriaRepository.ObtenerDeteccionPorId(deteccion.Id));

    }

    [TestMethod]
    public void confirmarDeteccion_llamaADeteccionConfirmar()
    {
        DeteccionEnMemoriaRepository deteccionEnMemoriaRepository = new DeteccionEnMemoriaRepository();
        Deteccion deteccion = new Deteccion(ItemA(), ItemB());
        deteccionEnMemoriaRepository.AgregarDeteccion(deteccion);
        deteccionEnMemoriaRepository.ConfirmarDeteccion(deteccion.Id);
        Assert.AreEqual("Confirmado", deteccion.Estado);

    }
    [TestMethod]
    public void DescartarDeteccion_llamaADeteccionDescartar()
    {
        DeteccionEnMemoriaRepository deteccionEnMemoriaRepository = new DeteccionEnMemoriaRepository();
        Deteccion deteccion = new Deteccion(ItemA(), ItemB());
        deteccionEnMemoriaRepository.AgregarDeteccion(deteccion);
        deteccionEnMemoriaRepository.DescartarDeteccion(deteccion.Id);
        Assert.AreEqual("Descartado", deteccion.Estado);

    }
    [TestMethod]
    
    public void TieneDeteccionesPendientesTest()
    {
        DeteccionEnMemoriaRepository deteccionEnMemoriaRepository = new DeteccionEnMemoriaRepository();
        Deteccion deteccion = new Deteccion(ItemA(), ItemB());
        deteccionEnMemoriaRepository.AgregarDeteccion(deteccion);
        Assert.AreEqual(true,  deteccionEnMemoriaRepository.TieneDeteccionesPendientes(ItemA().Id));
    }
}




