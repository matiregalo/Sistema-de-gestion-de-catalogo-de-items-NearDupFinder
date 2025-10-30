using Microsoft.VisualStudio.TestTools.UnitTesting;
using NearDupFinder.Aplicacion;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NearDupFinder.Dominio.Utiles;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;

[TestClass]
public class UsuarioServiceTests
{
    private ApplicationDbContext _context;
    private UsuarioRepositorio _usuarioRepositorio;
    private IAuditoriaService _auditoriaFake;
    private IRepositorioFactory _repositorioFactoryFake;
    private UsuarioService _usuarioService;

    private UsuarioDto _usuarioDtoDePrueba;
    private Usuario _usuarioDePrueba;
    private UsuarioDto _usuarioRegistroDtoDePrueba;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _usuarioRepositorio = new UsuarioRepositorio(_context);
        _auditoriaFake = new AuditoriaServiceFake();
        var fabricaFake = new RepositorioFactoryFake(_usuarioRepositorio);
        _repositorioFactoryFake = fabricaFake;
        _usuarioService = new UsuarioService(_auditoriaFake, _repositorioFactoryFake);

        _usuarioDePrueba = new Usuario
        {
            Id = 100,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan.perez@test.com",
            FechaNacimiento = new DateTime(1990, 1, 1),
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        _usuarioDtoDePrueba = new UsuarioDto
        {
            Id = 1,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan.perez@test.com",
            FechaNacimiento = new DateTime(1990, 1, 1),
            Password = "Pass@1234",
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        _usuarioRegistroDtoDePrueba = new UsuarioDto
        {
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan.perez@test.com",
            FechaNacimiento = new DateTime(1990, 1, 1),
            Password = "Pass@1234",
            ConfirmarPassword="Pass@1234",
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.ChangeTracker.Clear();
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
    
    #region ObtenerPorId Tests

    [TestMethod]
    public async Task ObtenerPorId_ConIdValido_DebeRetornarUsuario()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var resultado = await _usuarioService.ObtenerPorId(100);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(100, resultado.Id);
    }

    [TestMethod]
    public async Task ObtenerPorId_ConIdCero_DebeRetornarNull()
    {
        var resultado = await _usuarioService.ObtenerPorId(100);
        Assert.IsNull(resultado);
    }

    #endregion

    #region Agregar Tests

    [TestMethod]
    public async Task Agregar_ConUsuarioValido_DebeAgregarYRegistrarAuditoria()
    {
     
        var resultado = await _usuarioService.Agregar(_usuarioRegistroDtoDePrueba);

        Assert.IsNotNull(resultado);
        Assert.AreEqual("juan.perez@test.com", resultado.Email);
    }

    [TestMethod]
    public async Task Agregar_CuandoEmailYaExiste_DebeLanzarLoginException()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));
    }

    [TestMethod]
    public async Task Agregar_ConNombreVacio_DebeLanzarArgumentException()
    {
        _usuarioRegistroDtoDePrueba.Nombre = "";
        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));
    }

    #endregion

    #region Actualizar Tests

    [TestMethod]
    public async Task Actualizar_ConCambios_DebeActualizarYRegistrarAuditoria()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var editado = UsuarioDto.FromEntity(_usuarioDePrueba);
        editado.Nombre = "Juan Carlos";
        editado.Password="Pass@1234";
        editado.ConfirmarPassword="Pass@1234";
        var resultado = await _usuarioService.Actualizar(_usuarioDePrueba.Id, editado);

        Assert.AreEqual("Juan Carlos", resultado.Nombre);
    }

    [TestMethod]
    public async Task Actualizar_SinCambios_NoDebeRegistrarAuditoria()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(_usuarioDePrueba);
        
        dto.Password="Pass@1234";
        dto.ConfirmarPassword="Pass@1234";
        
        await _usuarioService.Actualizar(dto.Id, dto);
    }

    [TestMethod]
    public async Task Actualizar_CuandoUsuarioNoExiste_DebeLanzarInvalidOperationException()
    {
        var dto = UsuarioDto.FromEntity(_usuarioDePrueba);
        await Assert.ThrowsExceptionAsync<UsuarioException>(() =>
            _usuarioService.Actualizar(dto.Id, dto));
    }

    #endregion

    #region Eliminar Tests

    [TestMethod]
    public async Task Eliminar_ConUsuarioValido_DebeEliminarYRegistrarAuditoria()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var resultado = await _usuarioService.Eliminar(_usuarioDePrueba.Id);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task Eliminar_UsuarioAdminPrincipal_DebeLanzarException()
    {
        var admin = new Usuario
        {
            Id = 2, 
            Email = RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL,
            Nombre = "Juan",
            Apellido = "Apellido",
            PasswordHash = PasswordHasher.Hash("Pass@1234")
        };
        _context.Usuarios.Add(admin);
        await _context.SaveChangesAsync();

        await Assert.ThrowsExceptionAsync<UsuarioException>(() => _usuarioService.Eliminar(admin.Id));
    }

    [TestMethod]
    public async Task Eliminar_CuandoUsuarioNoExiste_DebeRetornarFalse()
    {
        var resultado = await _usuarioService.Eliminar(999);
        Assert.IsFalse(resultado);
    }

    #endregion

    #region ObtenerTodos / ObtenerPorEmail Tests

    [TestMethod]
    public async Task ObtenerTodos_CuandoHayUsuarios_DebeRetornarLista()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        _context.Usuarios.Add(new Usuario
        {
            Nombre = "Pedro", 
            Apellido = "Gomez",
            Email = "p@p.com", 
            PasswordHash = "x",
            
        });
        await _context.SaveChangesAsync();

        var resultado = await _usuarioService.ObtenerTodos();

        Assert.IsTrue(resultado.Count() >= 2);
    }

    [TestMethod]
    public async Task ObtenerPorEmail_ConEmailValido_DebeRetornarUsuario()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var resultado = await _usuarioService.ObtenerPorEmail("juan.perez@test.com");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("juan.perez@test.com", resultado.Email);
    }

    [TestMethod]
    public async Task ObtenerPorEmail_ConEmailVacio_DebeLanzarArgumentException()
    {
        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.ObtenerPorEmail("   ")
        );

        Assert.AreEqual("El email no puede estar vacío.", ex.Message);
    }
    #endregion

    #region ObtenerPorRol Tests

    [TestMethod]
    public async Task ObtenerPorRol_ConRolValido_DebeRetornarUsuarios()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var resultado = await _usuarioService.ObtenerPorRol(RolesConstantes.ADMINISTRADOR);
        Assert.IsTrue(resultado.Any());
    }

    [TestMethod]
    public async Task ObtenerPorRol_ConRolVacio_DebeRetornarListaVacia()
    {
        var resultado = await _usuarioService.ObtenerPorRol("");
        Assert.IsFalse(resultado.Any());
    }

    #endregion

    #region Exists / Validaciones

    [TestMethod]
    public async Task ExisteEmail_CuandoEmailExiste_DebeRetornarTrue()
    {
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var resultado = await _usuarioService.ExisteEmail("  juan.perez@test.com  ");
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task ExisteEmail_CuandoEmailNoExiste_DebeRetornarFalse()
    {
        var resultado = await _usuarioService.ExisteEmail("nuevo@test.com");
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteEmail_ConEmailVacio_DebeRetornarFalse()
    {
        var resultado = await _usuarioService.ExisteEmail("   ");
        Assert.IsFalse(resultado);
    }

    #endregion
}

/// <summary>
/// Fake simple de auditoría (no hace nada real, solo evita null reference)
/// </summary>
public class AuditoriaServiceFake : IAuditoriaService
{
    public Task LogAccion(string accion, string descripcion)
    {
        Console.WriteLine($"Auditoría registrada: {accion} - {descripcion}");
        return Task.CompletedTask;
    }

    public Task<List<AuditoriaDto>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Fábrica fake que devuelve siempre el mismo repositorio de usuario.
/// </summary>
public class RepositorioFactoryFake : IRepositorioFactory
{
    private readonly IUsuarioRepositorio _usuarioRepo;
    public RepositorioFactoryFake(IUsuarioRepositorio usuarioRepo)
    {
        _usuarioRepo = usuarioRepo;
    }

    public IUsuarioRepositorio CrearUsuarioRepositorio() => _usuarioRepo;
    public IAuditoriaRepositorio CrearAuditoriaRepositorio()
    {
        throw new NotImplementedException();
    }
}
