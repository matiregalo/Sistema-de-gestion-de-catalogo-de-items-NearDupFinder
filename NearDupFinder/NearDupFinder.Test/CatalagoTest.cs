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
     [TestMethod]
        public void CatalogoProductos_TituloMayor120_LanzaCatalogoProductosException()
        {
            string titulo = new string('A', 121);
            CatalogoProductosException exception = Assert.ThrowsException<CatalogoProductosException>(() =>
            {
                CatalogoProductos catalogoProductos = new CatalogoProductos(titulo);
            });
    
            Assert.AreEqual("El titulo debe tener una longitud menor a 120 caracteres", exception.Message);
        }

}
