using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;

[TestClass]
public class CatalagoTest
{
    [TestMethod]
    public void CatalogoProductos_TituloVacio_LanzaCatalogoProductosException()
    {
        CatalogoProductosException exception = Assert.ThrowsException<CatalogoProductosException>(() =>
        {
            CatalogoProductos catalogoProductos = new CatalogoProductos("");
        });

        Assert.AreEqual("No se soporta títulos vacíos", exception.Message);
    }
}