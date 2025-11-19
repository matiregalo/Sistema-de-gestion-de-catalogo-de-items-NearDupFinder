using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Moq;
using NearDupFinder.Aplicacion;
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;
using ProyectoOb;

namespace NearDupFinder.Test;
using NearDupFinder.Dominio;
 
using NearDupFinder.Infraestructura.Repositorios;

[TestClass]
public class ItemEnMemoriaRepositoryTest
{
    private IItemRepositorio _itemRepositorio;
    private Catalogo catalogoTest;
    private IDeteccionRepositorio _deteccionRepositorio;
    private IRepositorioFactory _repositorioFactory;
    private ApplicationDbContext _context;
    private ICatalogoRepositorio _catalogoRepositorio;
    
    private IItemService _itemService;
    private IAuditoriaService auditoriaService; 
    private ICatalogoService catalogoService; 
    private ICsvParserService csvParserService;
    private Mock<INotificacionService> _mockNotificacionService;
    
    
    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _itemRepositorio = SqlContextUtils.CreateItemRepositorio(_context);
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);
        _catalogoRepositorio = _repositorioFactory.CrearCatalogoRepositorio();
        
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        csvParserService = new Mock<ICsvParserService>().Object;
        _mockNotificacionService = new Mock<INotificacionService>();
        catalogoTest = new Catalogo 
        { 
            Titulo = "Catalogo Test",
            Descripcion = "Test"
        };
    }
    
    private async Task<Catalogo> ObtenerOCrearCatalogo()
    {
        if (catalogoTest.Id > 0)
        {
            return catalogoTest;
        }
        
        await _catalogoRepositorio.Agregar(catalogoTest);
        return catalogoTest;
    }
    #region add
    
    [TestMethod]
    public async Task AddItemValido()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        
        var item = new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripcion Test",
            Catalogo = catalogo,
            Precio = 10,
            Stock = 1,
        };

        Assert.AreEqual(0, item.Id);

        await _itemRepositorio.Agregar(item);
        var itemAgregado = await _itemRepositorio.ObtenerPorId(item.Id);

        Assert.IsNotNull(itemAgregado);
        Assert.AreEqual(1, item.Id); 
        Assert.AreEqual(item.Titulo, itemAgregado.Titulo);
    }

    [TestMethod]
    public async Task Add_DosItems_IdsConsecutivos()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);
        item2.Titulo = "Producto 2";

        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);
        
        var todos = await _itemRepositorio.ObtenerTodos();

        Assert.AreEqual(1, item1.Id);
        Assert.AreEqual(2, item2.Id);
        Assert.AreEqual(2, todos.Count());
    }
    
    [TestMethod]
    public async Task Add_ItemDespuesDeDelete_ReutilizaIdsCorrectamente()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);

        await _itemRepositorio.Agregar(item1); 
        await _itemRepositorio.Agregar(item2); 

        await _itemRepositorio.Eliminar(item1.Id);

        var item3 = CrearItemValido(catalogo);
        await _itemRepositorio.Agregar(item3); 

        Assert.AreEqual(3, item3.Id);
    }
    
    [TestMethod]
    public async Task ItemNoExistenteNull()
    {
        var item = await _itemRepositorio.ObtenerPorId(999);
        Assert.IsNull(item);
    }

    [TestMethod]
    public async Task ItemsListaVacia()
    {
        var items = await _itemRepositorio.ObtenerTodos();
        Assert.IsNotNull(items);
        Assert.AreEqual(0, ((List<Item>)items).Count);
    }
    
   #endregion
    #region update
    [TestMethod]
    public async Task Update_ItemExistente_DebeActualizarse()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item = CrearItemValido(catalogo);
        await _itemRepositorio.Agregar(item);
            
        
        item.Titulo = "Título Actualizado";
        item.Descripcion = "Descripción Actualizada";
        await  _itemRepositorio.Actualizar(item);
            
        
        var itemActualizado = await  _itemRepositorio.ObtenerPorId(item.Id);
        Assert.AreEqual("Título Actualizado", itemActualizado.Titulo);
        Assert.AreEqual("Descripción Actualizada", itemActualizado.Descripcion);
    }

    [TestMethod]
    public async Task Update_ItemNoExiste_DebeLanzarExcepcion()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item = CrearItemValido(catalogo);
        
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () => await _itemRepositorio.Actualizar(item));
    }
    #endregion 
    
    
    #region delete
    [TestMethod]
    public async Task Delete_ItemExistente_DebeEliminarse()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item = CrearItemValido(catalogo);
        await _itemRepositorio.Agregar(item);
        await _itemRepositorio.Eliminar(item.Id);
        
        var itemEliminado = await _itemRepositorio.ObtenerPorId(item.Id);
        Assert.IsNull(itemEliminado);
    }

    [TestMethod]
    public async Task Delete_ItemNoExiste_DebeLanzarExcepcion()
    {
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () => await _itemRepositorio.Eliminar(999));
    }

    [TestMethod]
    public async Task Delete_DebeReducirCantidad()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);
        item2.Titulo = "Producto 2";
        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);
        await _itemRepositorio.Eliminar(item1.Id);
        var items = await _itemRepositorio.ObtenerTodos();
        Assert.AreEqual(1, items.Count());
        Assert.AreEqual(item2.Id, items.First().Id);
    }

    [TestMethod]
    public async Task Delete_ItemConDetecciones_DebeEliminarDetecciones()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);
        item1.Titulo = "iPhone 13 Negro 128GB";
        item1.Descripcion = "Smartphone Apple iPhone 13 de 128GB color negro con pantalla Super Retina XDR";
        item2.Titulo = "iPhone 13 Pro Negro 128GB";
        item2.Descripcion = "Smartphone Apple iPhone 13 Pro de 128GB color negro con pantalla Super Retina XDR";

        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);

        var deteccion = new Deteccion(item1, item2);
        await _deteccionRepositorio.Agregar(deteccion);

        var deteccionesAntes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, deteccionesAntes.Count());

        await _itemRepositorio.Eliminar(item1.Id);

        var deteccionesDespues = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(0, deteccionesDespues.Count());
    }

    [TestMethod]
    public async Task Delete_ItemQueEsCanonico_DebeRemoverDelCluster()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);
        var item3 = CrearItemValido(catalogo);

        item1.Titulo = "iPhone 13";
        item1.Descripcion = "Descripcion larga para iPhone 13";
        item2.Titulo = "iPhone 13 Pro";
        item2.Descripcion = "Descripcion larga para iPhone 13 Pro";
        item3.Titulo = "iPhone 13 Max";
        item3.Descripcion = "Descripcion larga para iPhone 13 Max";

        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);
        await _itemRepositorio.Agregar(item3);

        var clusterRepo = SqlContextUtils.CreateClusterRepositorio(_context);
        var gestorClusters = new GestorClusters(clusterRepo);

        await gestorClusters.ConfirmarDuplicado(item1, item2, 1);
        await gestorClusters.ConfirmarDuplicado(item1, item3, 1);

        var cluster = await gestorClusters.ObtenerCluster(item1);
        Assert.IsNotNull(cluster);
        var canonicoId = cluster.Canonico.Id;

        await _itemRepositorio.Eliminar(canonicoId);

        var canonicoEliminado = await _itemRepositorio.ObtenerPorId(canonicoId);
        Assert.IsNull(canonicoEliminado);
    }

    #endregion 
    
    private Item CrearItemValido(Catalogo catalogo = null)
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Catalogo = catalogo ?? catalogoTest,
            Precio = 10,
            Stock = 1,
        };
    }

    #region ObtenerSiguienteId

    [TestMethod]
    public async Task ObtenerSiguienteId_CuandoNoHayItems_DebeRetornar1()
    {
        var siguienteId = await _itemRepositorio.ObtenerSiguienteId();
        Assert.AreEqual(1, siguienteId);
    }

    [TestMethod]
    public async Task ObtenerSiguienteId_CuandoHayItems_DebeRetornarMaxIdMasUno()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);
        var item3 = CrearItemValido(catalogo);

        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);
        await _itemRepositorio.Agregar(item3);

        var siguienteId = await _itemRepositorio.ObtenerSiguienteId();
        Assert.AreEqual(4, siguienteId);
    }

    [TestMethod]
    public async Task ObtenerSiguienteId_DespuesDeEliminar_DebeRetornarMaxIdMasUno()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);
        var item3 = CrearItemValido(catalogo);

        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);
        await _itemRepositorio.Agregar(item3);

        await _itemRepositorio.Eliminar(item2.Id);

        var siguienteId = await _itemRepositorio.ObtenerSiguienteId();
        Assert.AreEqual(4, siguienteId); 
    }

    #endregion

    #region Actualizar - Casos adicionales

    [TestMethod]
    public async Task Actualizar_ItemConDetecciones_DebeEliminarDetecciones()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item1 = CrearItemValido(catalogo);
        var item2 = CrearItemValido(catalogo);
        item1.Titulo = "iPhone 13 Negro 128GB";
        item1.Descripcion = "Smartphone Apple iPhone 13 de 128GB color negro con pantalla Super Retina XDR";
        item2.Titulo = "iPhone 13 Pro Negro 128GB";
        item2.Descripcion = "Smartphone Apple iPhone 13 Pro de 128GB color negro con pantalla Super Retina XDR";

        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);

        var deteccion = new Deteccion(item1, item2);
        await _deteccionRepositorio.Agregar(deteccion);

        var deteccionesAntes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, deteccionesAntes.Count());

        item1.Titulo = "iPhone 14 Negro 256GB";
        await _itemRepositorio.Actualizar(item1);

        var deteccionesDespues = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(0, deteccionesDespues.Count());
    }

    [TestMethod]
    public async Task Actualizar_CambioDeCatalogo_DebeActualizarCatalogo()
    {
        var catalogo1 = await ObtenerOCrearCatalogo();
        var catalogo2 = new Catalogo
        {
            Titulo = "Nuevo Catálogo",
            Descripcion = "Descripción del nuevo catálogo"
        };
        await _catalogoRepositorio.Agregar(catalogo2);

        var item = CrearItemValido(catalogo1);
        await _itemRepositorio.Agregar(item);

        item.Catalogo = catalogo2;
        await _itemRepositorio.Actualizar(item);

        var itemActualizado = await _itemRepositorio.ObtenerPorId(item.Id);
        Assert.IsNotNull(itemActualizado.Catalogo);
        Assert.AreEqual(catalogo2.Id, itemActualizado.Catalogo.Id);
        Assert.AreEqual("Nuevo Catálogo", itemActualizado.Catalogo.Titulo);
    }

    [TestMethod]
    public async Task Actualizar_ItemInvalido_DebeLanzarInvalidItemException()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item = CrearItemValido(catalogo);
        await _itemRepositorio.Agregar(item);

        item.Titulo = ""; 

        await Assert.ThrowsExceptionAsync<InvalidItemException>(
            async () => await _itemRepositorio.Actualizar(item)
        );
    }

    #endregion

    #region ExisteItemConCatalogo

    [TestMethod]
    public async Task ExisteItemConCatalogo_CuandoExiste_DebeRetornarTrue()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item = CrearItemValido(catalogo);
        await _itemRepositorio.Agregar(item);

        var existe = await _itemRepositorio.ExisteItemConCatalogo(catalogo.Id);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public async Task ExisteItemConCatalogo_CuandoNoExiste_DebeRetornarFalse()
    {
        var existe = await _itemRepositorio.ExisteItemConCatalogo(999);

        Assert.IsFalse(existe);
    }

    #endregion

    #region ExisteId

    [TestMethod]
    public async Task ExisteId_CuandoExiste_DebeRetornarTrue()
    {
        var catalogo = await ObtenerOCrearCatalogo();
        var item = CrearItemValido(catalogo);
        await _itemRepositorio.Agregar(item);

        var existe = await _itemRepositorio.ExisteId(item.Id);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public async Task ExisteId_CuandoNoExiste_DebeRetornarFalse()
    {
        var existe = await _itemRepositorio.ExisteId(999);

        Assert.IsFalse(existe);
    }

    #endregion

    [TestMethod]
    public async Task Add_ItemConSimilitudAlta_DebeCrearDeteccion()
    {
        var catalogo = await ObtenerOCrearCatalogo();
       
        var mockRepo = new Mock<IAuditoriaRepositorio>();
        var mockAuthStateProvider = new Mock<AuthenticationStateProvider>();
        var mockRepoFactory = new Mock<IRepositorioFactory>();

        var userEmail = "usuario.logueado@test.com";
        var claims = new[] { new Claim(ClaimTypes.Email, userEmail) };
        var identity = new ClaimsIdentity(claims, "TestAuthentication");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        var authState = new AuthenticationState(claimsPrincipal);
        
        mockAuthStateProvider
            .Setup(x => x.GetAuthenticationStateAsync())
            .ReturnsAsync(authState);

        auditoriaService = new AuditoriaService(mockRepoFactory.Object, mockAuthStateProvider.Object);
        catalogoService = new CatalogoService(_repositorioFactory);
        _itemService = new ItemService(_repositorioFactory, auditoriaService, csvParserService, catalogoService, _deteccionRepositorio, _mockNotificacionService.Object);

        
        var item1 = new Item()
        {
            Titulo = "iPhone 13 128GB Negro",
            Descripcion = "Smartphone Apple 128GB color negro",
            Marca = "Apple",
            Modelo = "13 128GB",
            Catalogo = catalogo,
            Precio = 10,
            Stock = 1,
        };

        var item2 = new Item
        {
            Titulo = "iPhone 13 128GB Negro",
            Descripcion = "Teléfono Apple 128GB color negro", 
            Marca = "Apple",
            Modelo = "13 128GB",
            Catalogo = catalogo,
            Precio = 10,
            Stock = 1,
        };
        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);

        var itemDto1 = ItemDto.FromEntity(item1);
        var itemDto2 = ItemDto.FromEntity(item2);


        await _itemService.EjecutarDeteccionAutomatica(itemDto1);
        await _itemService.EjecutarDeteccionAutomatica(itemDto2);
        
        var lista = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(2,lista.Count());
        var deteccion = lista.First();
        Assert.AreEqual("Pendiente", deteccion.Estado);
        Assert.IsTrue(deteccion.Score >= 0.60);
    }
}
    
