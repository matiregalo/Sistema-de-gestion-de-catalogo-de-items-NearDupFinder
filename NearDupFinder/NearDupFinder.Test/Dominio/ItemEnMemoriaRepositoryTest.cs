using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Moq;
using NearDupFinder.Aplicacion;
using NearDupFinder.Aplicacion.DTOs;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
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
    
    private IItemService _itemService;
    private IAuditoriaService auditoriaService; 
    private ICatalogoService catalogoService; 
    private ICsvParserService csvParserService;
 
    
    
    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _itemRepositorio = SqlContextUtils.CreateItemRepositorio(_context);
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);
       
    
        catalogoTest = new Catalogo 
        { 
            Id = 1, 
            Titulo = "Catalogo Test",
            Descripcion = "Test"
        };
    }
    #region add
    
    [TestMethod]
    public async Task AddItemValido()
    {
        
        var item = new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripcion Test",
            Catalogo = catalogoTest,
            Precio = 10,
            Stock = 1,
        };

        Assert.AreEqual(0, item.Id); // 0 antes de agregar

        await _itemRepositorio.Agregar(item);
        var itemAgregado = await _itemRepositorio.ObtenerPorId(item.Id);

        Assert.IsNotNull(itemAgregado);
        Assert.AreEqual(1, item.Id); //  1 despues de agregar
        Assert.AreEqual(item.Titulo, itemAgregado.Titulo);
    }

    [TestMethod]
    public async Task Add_DosItems_IdsConsecutivos()
    {
        var item1 = CrearItemValido();
        var item2 = CrearItemValido();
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
        var item1 = CrearItemValido();
        var item2 = CrearItemValido();

        await _itemRepositorio.Agregar(item1); 
        await _itemRepositorio.Agregar(item2); 

        await _itemRepositorio.Eliminar(item1.Id);

        var item3 = CrearItemValido();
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
    
    [TestMethod]
    public void Add_ItemConTituloNull()
    {
        
        var item = new Item
        {
            Titulo = null, 
            Descripcion = "Descripcion valida",
            Catalogo = catalogoTest
        };

       
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => _itemRepositorio.Agregar(item));

        Assert.AreEqual("El titulo es obligatorio",excepcion.Message);
    }
    
    [TestMethod]
    public void Add_ItemConDescripcionVacia()
    {
        
        var item = new Item
        {
            Titulo = "Título valido",
            Descripcion = "", 
            Catalogo = catalogoTest
        };

        var excepcion = Assert.ThrowsException<InvalidItemException>(() => _itemRepositorio.Agregar(item));

        Assert.AreEqual("La descripcion es obligatorio",excepcion.Message);
    }
    
    
    [TestMethod]
    public void Add_ItemConCatalogoNull()
    {
        var item = new Item
        {
            Titulo = "Titulo valido",
            Descripcion = "Descripcion valida",
            Catalogo = null 
        };

       
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => _itemRepositorio.Agregar(item));

        Assert.AreEqual("El catalogo es obligatorio",excepcion.Message);
    }
    #endregion
    #region update
    [TestMethod]
    public async Task Update_ItemExistente_DebeActualizarse()
    {
        
        var item = CrearItemValido();
        await _itemRepositorio.Agregar(item);
            
        
        item.Titulo = "Título Actualizado";
        item.Descripcion = "Descripción Actualizada";
        await  _itemRepositorio.Actualizar(item);
            
        
        var itemActualizado = await  _itemRepositorio.ObtenerPorId(item.Id);
        Assert.AreEqual("Título Actualizado", itemActualizado.Titulo);
        Assert.AreEqual("Descripción Actualizada", itemActualizado.Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public void Update_ItemNoExiste_DebeLanzarExcepcion()
    {
        var item = CrearItemValido();
        _itemRepositorio.Actualizar(item);
    }
    #endregion 
    
    
    #region delete
    [TestMethod]
    public async Task Delete_ItemExistente_DebeEliminarse()
    {
        
        var item = CrearItemValido();
        await _itemRepositorio.Agregar(item);
        await _itemRepositorio.Eliminar(item.Id);
        
        var itemEliminado = await _itemRepositorio.ObtenerPorId(item.Id);
        Assert.IsNull(itemEliminado);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public void Delete_ItemNoExiste_DebeLanzarExcepcion()
    {
        _itemRepositorio.Eliminar(999);
    }

    [TestMethod]
    public async Task Delete_DebeReducirCantidad()
    {
        
        var item1 = CrearItemValido();
        var item2 = CrearItemValido();
        item2.Titulo = "Producto 2";
        await _itemRepositorio.Agregar(item1);
        await _itemRepositorio.Agregar(item2);
        await _itemRepositorio.Eliminar(item1.Id);
        var items = await _itemRepositorio.ObtenerTodos();
        Assert.AreEqual(1, items.Count());
        Assert.AreEqual(item2.Id, items.First().Id);
    }

   
    
    #endregion 
    
    //crear item valido
    private Item CrearItemValido()
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Catalogo = catalogoTest,
            Precio = 10,
            Stock = 1,
        };
    }
     
    [TestMethod]
    public async Task Add_ItemConSimilitudAlta_DebeCrearDeteccion()
    {
       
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
        _itemService = new ItemService(_repositorioFactory, auditoriaService, csvParserService, catalogoService, _deteccionRepositorio);

        
        var item1 = new Item()
        {
            Titulo = "iPhone 13 128GB Negro",
            Descripcion = "Smartphone Apple 128GB color negro",
            Marca = "Apple",
            Modelo = "13 128GB",
            Catalogo = catalogoTest,
            Precio = 10,
            Stock = 1,
        };

        var item2 = new Item
        {
            Titulo = "iPhone 13 128GB Negro",
            Descripcion = "Teléfono Apple 128GB color negro", 
            Marca = "Apple",
            Modelo = "13 128GB",
            Catalogo = catalogoTest,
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
        Assert.AreEqual(1,lista.Count());
        var deteccion = lista.First();
        Assert.AreEqual("Pendiente", deteccion.Estado);
        Assert.IsTrue(deteccion.Score >= 0.60);
    }
}
    
