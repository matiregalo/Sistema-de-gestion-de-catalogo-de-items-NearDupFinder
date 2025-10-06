using NearDupFinder.Dominio;

namespace ProyectoOb;

[TestClass]
public class DeteccionRepositorioTests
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
    public void UnitTest()
    {
        DeteccionRepositorio deteccionRepositorio = new DeteccionRepositorio();
        Deteccion deteccion = new Deteccion(ItemA(), ItemB());
        deteccionRepositorio.AgregarDeteccion(deteccion);
        var lista = deteccionRepositorio.ObtenerDeteccionesPendientes();

        Assert.AreEqual(1, deteccionRepositorio.ObtenerDeteccionesPendientes().Count);
        Assert.AreEqual(deteccion, lista[0]);
    }
}

public class DeteccionRepositorio : IDeteccionRepositorio
{
    private readonly List<Deteccion> listaDetecciones;
    public DeteccionRepositorio()
    {
        listaDetecciones = new List<Deteccion>();
    }

    public void AgregarDeteccion(Deteccion deteccion)
    {
        deteccion.Id = listaDetecciones.Any() 
            ? listaDetecciones.Max(x => x.Id) + 1 
            : 1;
        listaDetecciones.Add(deteccion);
    }
    public List<Deteccion> ObtenerDeteccionesPendientes()
    {
        return listaDetecciones
            .Where(d => d.Estado == "Pendiente")
            .OrderByDescending(d => d.Score)
            .ThenBy(d => d.IdMenor)
            .ThenBy(d => d.IdMayor)
            .ToList();
    }

}

public interface IDeteccionRepositorio
{ 
    void AgregarDeteccion(Deteccion deteccion);
    List<Deteccion> ObtenerDeteccionesPendientes();
}

