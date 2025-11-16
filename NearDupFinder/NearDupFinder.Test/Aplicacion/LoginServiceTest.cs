using NearDupFinder.Aplicacion;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesRepositorios;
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
    private SeguridadService _seguridadService;
    private LoginService _loginService;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _usuarioRepositorio = SqlContextUtils.CreateUsuarioRepositorio(_context);
        _seguridadService = new SeguridadService(_usuarioRepositorio);
        _loginService = new LoginService(_seguridadService);
    }

    [TestMethod]
    public async Task Autenticar_ConUsuarioEnBD_DebeRetornarUsuario()
    {
       var email = "test@ejemplo.com";
        var password = "clave123";
        var apellido = "Gomez";
        var nombre = "Juan";
        var hash = PasswordHasher.Hash(password);

        _context.Usuarios.Add(new Usuario { Nombre=nombre,Apellido =apellido,Email = email, PasswordHash = hash });
        await _context.SaveChangesAsync();

       var resultado = await _loginService.Autenticar(email, password);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(email, resultado.Usuario.Email);
    }

    [TestMethod]
    public async Task Autenticar_ConPasswordIncorrecto_DebeRetornarNull()
    {
      var email = "test@ejemplo.com";
        var password = "clave123";
        var apellido = "Gomez";
        var nombre = "Juan";
        var hash = PasswordHasher.Hash(password);

        _context.Usuarios.Add(new Usuario {Nombre=nombre,Apellido =apellido, Email = email, PasswordHash = hash });
        await _context.SaveChangesAsync();

       var resultado = await _loginService.Autenticar(email, "incorrecta");

        Assert.IsNull(resultado);
    }
}
