using NearDupFinder.Aplicacion;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using Moq;
using Microsoft.AspNetCore.Http;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Utiles;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;

[TestClass]
public class LoginServiceTests
{
    private IUsuarioRepositorio _usuarioRepositorio;

    private IRepositorioFactory _repositorioFactory;

    private ApplicationDbContext _context;
    private Seguridad _seguridad;
    private LoginService _loginService;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _usuarioRepositorio = SqlContextUtils.CreateUsuarioRepositorio(_context);
        _seguridad = new Seguridad(_usuarioRepositorio);
        _loginService = new LoginService(_seguridad);
    }

    [TestMethod]
    public async Task Autenticar_ConUsuarioEnBD_DebeRetornarUsuario()
    {
        // Arrange
        var email = "test@ejemplo.com";
        var password = "clave123";
        var apellido = "Gomez";
        var nombre = "Juan";
        var hash = PasswordHasher.Hash(password);

        _context.Usuarios.Add(new Usuario { Nombre=nombre,Apellido =apellido,Email = email, PasswordHash = hash });
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _loginService.Autenticar(email, password);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(email, resultado.Usuario.Email);
    }

    [TestMethod]
    public async Task Autenticar_ConPasswordIncorrecto_DebeRetornarNull()
    {
        // Arrange
        var email = "test@ejemplo.com";
        var password = "clave123";
        var apellido = "Gomez";
        var nombre = "Juan";
        var hash = PasswordHasher.Hash(password);

        _context.Usuarios.Add(new Usuario {Nombre=nombre,Apellido =apellido, Email = email, PasswordHash = hash });
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _loginService.Autenticar(email, "incorrecta");

        // Assert
        Assert.IsNull(resultado);
    }
}
