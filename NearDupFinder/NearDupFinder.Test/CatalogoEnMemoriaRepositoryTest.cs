
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;

namespace ProyectoOb;

[TestClass]
public class CatalogoEnMemoriaRepositoryTest
{
    [TestMethod]
    public void crearCatalogo()
    {
        CatalogoEnMemoriaRepository catalogoEnMemoriaRepository = new CatalogoEnMemoriaRepository();
        CatalogoProductos nuevoCatalogoProducto = new CatalogoProductos("titulo", "descripcion");
        catalogoEnMemoriaRepository.addCatalogoProducto(nuevoCatalogoProducto);
        var lista = catalogoEnMemoriaRepository.GetAll();
        Assert.AreEqual(1, catalogoEnMemoriaRepository.GetAll().Count);
        Assert.AreEqual(nuevoCatalogoProducto, lista[0]);
    }

    [TestMethod]
    public void AgregaCatalogoNull_ArgumentNullException()
    {
        CatalogoEnMemoriaRepository catalogoEnMemoriaRepository = new CatalogoEnMemoriaRepository();
        ArgumentNullException exception = Assert.ThrowsException<ArgumentNullException>(() =>
        {
            catalogoEnMemoriaRepository.addCatalogoProducto(null);
        });
        Assert.AreEqual("Value cannot be null. (Parameter 'catalogoProductos')", exception.Message);
    }
    [TestMethod]
    public void RemoveCatalogoNoExiste_CatalogoProductosException()
    {
        CatalogoEnMemoriaRepository catalogoEnMemoriaRepository = new CatalogoEnMemoriaRepository();
        CatalogoProductos nuevoCatalogoProducto = new CatalogoProductos("titulo", "descripcion");
        CatalogoProductosException exception = Assert.ThrowsException<CatalogoProductosException>(() =>
        {
            catalogoEnMemoriaRepository.removeCatalogoProducto(nuevoCatalogoProducto);
        });
        Assert.AreEqual("El catálogo no existe en la lista.", exception.Message);
    }
    [TestMethod]
    public void RemoveCatalogoExiste()
    {
        CatalogoEnMemoriaRepository catalogoEnMemoriaRepository = new CatalogoEnMemoriaRepository();
        CatalogoProductos nuevoCatalogoProducto = new CatalogoProductos("titulo", "descripcion");
        catalogoEnMemoriaRepository.addCatalogoProducto(nuevoCatalogoProducto);
        catalogoEnMemoriaRepository.removeCatalogoProducto(nuevoCatalogoProducto);
        var lista = catalogoEnMemoriaRepository.GetAll();
        Assert.AreEqual(0, lista.Count);
    }
    [TestMethod]
    public void UpdateCatalogo_ValoresValidos_DeberiaActualizar()
    {
        CatalogoEnMemoriaRepository catalogoEnMemoriaRepository = new CatalogoEnMemoriaRepository();
        CatalogoProductos catalogo = new CatalogoProductos("titulo", "descripcion");
        catalogoEnMemoriaRepository.addCatalogoProducto(catalogo);

        catalogoEnMemoriaRepository.Update(catalogo,"titulo nuevo" ,"descripcion nueva" );
        
        Assert.AreEqual("titulo nuevo", catalogoEnMemoriaRepository.GetAll()[0].Titulo);
        Assert.AreEqual("descripcion nueva", catalogoEnMemoriaRepository.GetAll()[0].Descripcion);
    }
}