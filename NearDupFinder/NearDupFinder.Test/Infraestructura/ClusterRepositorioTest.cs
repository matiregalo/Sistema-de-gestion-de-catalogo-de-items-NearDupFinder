using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Test.Context;

namespace NearDupFinder.Test.Infraestructura;

[TestClass]
public class ClusterRepositorioTest
{
    private ApplicationDbContext _context;
    private IClusterRepositorio _clusterRepositorio;
    private Catalogo _catalogo;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _clusterRepositorio = SqlContextUtils.CreateClusterRepositorio(_context);

        _catalogo = new Catalogo(1, "Catalogo Test", "Descripcion Test");
        _context.Catalogos.Add(_catalogo);
        _context.SaveChanges();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private Item CrearItem(int id, string titulo, string descripcion)
    {
        return new Item
        {
            Id = id,
            Titulo = titulo,
            Descripcion = descripcion,
            Precio = 100,
            Stock = 10,
            Catalogo = _catalogo
        };
    }

    [TestMethod]
    public async Task Agregar_ClusterValido_AgregaCorrectamente()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);

        await _clusterRepositorio.Agregar(cluster);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Miembros.Count);
    }

    [TestMethod]
    public async Task Agregar_ClusterNull_LanzaArgumentNullException()
    {
        var ex = await Assert.ThrowsExceptionAsync<ArgumentNullException>(async () =>
        {
            await _clusterRepositorio.Agregar(null);
        });

        Assert.AreEqual("cluster", ex.ParamName);
    }

    [TestMethod]
    public async Task Actualizar_ClusterExistente_ActualizaCorrectamente()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        var item3 = CrearItem(3, "Item 3", "Descripcion 3");
        _context.Items.AddRange(item1, item2, item3);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        cluster.Miembros.Add(item3);
        cluster.RecalcularCanonico();

        await _clusterRepositorio.Actualizar(cluster);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public async Task Actualizar_ClusterNull_LanzaArgumentNullException()
    {
        var ex = await Assert.ThrowsExceptionAsync<ArgumentNullException>(async () =>
        {
            await _clusterRepositorio.Actualizar(null);
        });

        Assert.AreEqual("cluster", ex.ParamName);
    }

    [TestMethod]
    public async Task Actualizar_ClusterNoExistente_LanzaItemNotFoundException()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        cluster.Id = 999;

        var ex = await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _clusterRepositorio.Actualizar(cluster);
        });

        StringAssert.Contains(ex.Message, "No se encontró el cluster con Id 999");
    }

    [TestMethod]
    public async Task Eliminar_ClusterExistente_EliminaCorrectamente()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        await _clusterRepositorio.Eliminar(cluster.Id);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task Eliminar_ClusterNoExistente_LanzaItemNotFoundException()
    {
        var ex = await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _clusterRepositorio.Eliminar(999);
        });

        StringAssert.Contains(ex.Message, "No se encontró el cluster con Id 999");
    }

    [TestMethod]
    public async Task AsignarItemACluster_ItemYClusterExisten_AsignaCorrectamente()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        var item3 = CrearItem(3, "Item 3", "Descripcion 3");
        _context.Items.AddRange(item1, item2, item3);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        await _clusterRepositorio.AsignarItemACluster(item3.Id, cluster.Id);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);
        Assert.IsNotNull(resultado);
        Assert.AreEqual(3, resultado.Miembros.Count);
    }

    [TestMethod]
    public async Task AsignarItemACluster_ClusterNoExiste_LanzaItemNotFoundException()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        _context.Items.Add(item1);
        await _context.SaveChangesAsync();

        var ex = await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _clusterRepositorio.AsignarItemACluster(item1.Id, 999);
        });

        StringAssert.Contains(ex.Message, "No se encontró el cluster con Id 999");
    }

    [TestMethod]
    public async Task AsignarItemACluster_ItemNoExiste_LanzaItemNotFoundException()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        var ex = await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _clusterRepositorio.AsignarItemACluster(999, cluster.Id);
        });

        StringAssert.Contains(ex.Message, "No se encontró el item con Id 999");
    }

    [TestMethod]
    public async Task AsignarItemACluster_ItemYaEnCluster_NoSeAgregaDuplicado()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        await _clusterRepositorio.AsignarItemACluster(item1.Id, cluster.Id);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);
        Assert.AreEqual(2, resultado.Miembros.Count);
    }

    [TestMethod]
    public async Task RemoverItemDeCluster_ItemEnCluster_RemueveCorrectamente()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        var item3 = CrearItem(3, "Item 3", "Descripcion 3");
        _context.Items.AddRange(item1, item2, item3);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2, item3 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        await _clusterRepositorio.RemoverItemDeCluster(item3.Id);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);
        Assert.AreEqual(2, resultado.Miembros.Count);
        Assert.IsFalse(resultado.Miembros.Any(m => m.Id == item3.Id));
    }

    [TestMethod]
    public async Task RemoverItemDeCluster_ItemNoEnCluster_LanzaItemNotFoundException()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var ex = await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _clusterRepositorio.RemoverItemDeCluster(999);
        });

        StringAssert.Contains(ex.Message, "No se encontró ningún cluster que contenga el item 999");
    }

    [TestMethod]
    public async Task ObtenerPorId_ClusterExiste_RetornaCluster()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(cluster.Id, resultado.Id);
        Assert.IsNotNull(resultado.Canonico);
        Assert.IsNotNull(resultado.Miembros);
    }

    [TestMethod]
    public async Task ObtenerPorId_ClusterNoExiste_RetornaNull()
    {
        var resultado = await _clusterRepositorio.ObtenerPorId(999);
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerTodos_ConClusters_RetornaTodos()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        var item3 = CrearItem(3, "Item 3", "Descripcion 3");
        var item4 = CrearItem(4, "Item 4", "Descripcion 4");
        _context.Items.AddRange(item1, item2, item3, item4);
        await _context.SaveChangesAsync();

        var cluster1 = new Cluster(new List<Item> { item1, item2 }, 1);
        var cluster2 = new Cluster(new List<Item> { item3, item4 }, 1);
        await _clusterRepositorio.Agregar(cluster1);
        await _clusterRepositorio.Agregar(cluster2);

        var resultado = await _clusterRepositorio.ObtenerTodos();

        Assert.AreEqual(2, resultado.Count);
        Assert.IsTrue(resultado.All(c => c.Canonico != null));
        Assert.IsTrue(resultado.All(c => c.Miembros != null && c.Miembros.Count > 0));
    }

    [TestMethod]
    public async Task ObtenerTodos_SinClusters_RetornaListaVacia()
    {
        var resultado = await _clusterRepositorio.ObtenerTodos();
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public async Task ObtenerPorCatalogo_ConClustersDeCatalogo_RetornaSoloDelCatalogo()
    {
        var catalogo2 = new Catalogo(2, "Catalogo 2", "Descripcion 2");
        _context.Catalogos.Add(catalogo2);
        await _context.SaveChangesAsync();

        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        var item3 = new Item
        {
            Id = 3,
            Titulo = "Item 3",
            Descripcion = "Descripcion 3",
            Precio = 100,
            Stock = 10,
            Catalogo = catalogo2
        };
        var item4 = new Item
        {
            Id = 4,
            Titulo = "Item 4",
            Descripcion = "Descripcion 4",
            Precio = 100,
            Stock = 10,
            Catalogo = catalogo2
        };
        _context.Items.AddRange(item1, item2, item3, item4);
        await _context.SaveChangesAsync();

        var cluster1 = new Cluster(new List<Item> { item1, item2 }, 1);
        var cluster2 = new Cluster(new List<Item> { item3, item4 }, 1);
        await _clusterRepositorio.Agregar(cluster1);
        await _clusterRepositorio.Agregar(cluster2);

        var resultado = await _clusterRepositorio.ObtenerPorCatalogo(_catalogo.Id);

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(_catalogo.Id, resultado[0].CatalogoId);
    }

    [TestMethod]
    public async Task ObtenerPorCatalogo_CatalogoSinClusters_RetornaListaVacia()
    {
        var resultado = await _clusterRepositorio.ObtenerPorCatalogo(999);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public async Task ObtenerPorItemCanonicoId_ItemEsCanonico_RetornaCluster()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        var resultado = await _clusterRepositorio.ObtenerPorItemCanonicoId(cluster.Canonico.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(cluster.Id, resultado.Id);
    }

    [TestMethod]
    public async Task ObtenerPorItemCanonicoId_ItemNoEsCanonico_RetornaNull()
    {
        var resultado = await _clusterRepositorio.ObtenerPorItemCanonicoId(999);
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerClusterIdPorItem_ItemEnCluster_RetornaClusterId()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        await _clusterRepositorio.Agregar(cluster);

        var resultado = await _clusterRepositorio.ObtenerClusterIdPorItem(item1.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(cluster.Id, resultado.Value);
    }

    [TestMethod]
    public async Task ObtenerClusterIdPorItem_ItemNoEnCluster_RetornaNull()
    {
        var resultado = await _clusterRepositorio.ObtenerClusterIdPorItem(999);
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task Agregar_ClusterConMiembrosNull_ManejaCorrectamente()
    {
        var item1 = CrearItem(1, "Item 1", "Descripcion 1");
        var item2 = CrearItem(2, "Item 2", "Descripcion 2");
        _context.Items.AddRange(item1, item2);
        await _context.SaveChangesAsync();

        var cluster = new Cluster(new List<Item> { item1, item2 }, 1);
        cluster.Miembros = null;

        await _clusterRepositorio.Agregar(cluster);

        var resultado = await _clusterRepositorio.ObtenerPorId(cluster.Id);
        Assert.IsNotNull(resultado);
    }
}
