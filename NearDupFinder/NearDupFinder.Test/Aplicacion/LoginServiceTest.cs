using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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

    [TestMethod]
    public async Task Autenticar_ConUsuarioInexistente_DebeRetornarNull()
    {
        // Arrange
        var email = "noexiste@ejemplo.com";
        var password = "cualquiera";

        // Act
        var resultado = await _loginService.Autenticar(email, password);

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task Autenticar_ConCredencialesCorrectas_DebeRetornarClaimsPrincipalConClaims()
    {
        // Arrange
        var email = "test@ejemplo.com";
        var password = "clave123";
        var apellido = "Gomez";
        var nombre = "Juan";
        var hash = PasswordHasher.Hash(password);

        var usuario = new Usuario
        {
            Nombre = nombre,
            Apellido = apellido,
            Email = email,
            PasswordHash = hash,
            Roles = new List<string> { "Admin", "Usuario" }
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _loginService.Autenticar(email, password);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.IsNotNull(resultado.Principal);
        Assert.IsNotNull(resultado.AuthProps);

        // Verificar claims
        var claims = resultado.Principal.Claims.ToList();
        Assert.IsTrue(claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Email && c.Value == email));
        Assert.IsTrue(claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Name && c.Value == nombre));

        // Verificar roles
        var roleClaims = claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).ToList();
        Assert.AreEqual(2, roleClaims.Count);
        Assert.IsTrue(roleClaims.Any(c => c.Value == "Admin"));
        Assert.IsTrue(roleClaims.Any(c => c.Value == "Usuario"));
    }

    [TestMethod]
    public async Task Autenticar_ConCredencialesCorrectas_DebeConfigurarAuthenticationPropertiesCorrectamente()
    {
        // Arrange
        var email = "test@ejemplo.com";
        var password = "clave123";
        var hash = PasswordHasher.Hash(password);

        _context.Usuarios.Add(new Usuario
        {
            Nombre = "Juan",
            Apellido = "Gomez",
            Email = email,
            PasswordHash = hash
        });
        await _context.SaveChangesAsync();

        var antes = DateTimeOffset.UtcNow;

        // Act
        var resultado = await _loginService.Autenticar(email, password);

        var despues = DateTimeOffset.UtcNow.AddMinutes(60);

        // Assert
        Assert.IsNotNull(resultado.AuthProps);
        Assert.IsTrue(resultado.AuthProps.IsPersistent);
        Assert.IsNotNull(resultado.AuthProps.ExpiresUtc);
        Assert.IsTrue(resultado.AuthProps.ExpiresUtc >= antes.AddMinutes(59));
        Assert.IsTrue(resultado.AuthProps.ExpiresUtc <= despues.AddMinutes(1));
    }

    [TestMethod]
    public async Task LoginAsync_ConUsuarioValido_DebeEjecutarSignInAsync()
    {
        // Arrange
        var usuarioDto = new NearDupFinder.Interfaces.Dtos.UsuarioDto
        {
            Id = 1,
            Nombre = "Juan",
            Apellido = "Gomez",
            Email = "test@ejemplo.com",
            Roles = new List<string> { "Admin" }
        };

        // Mock HttpContext
        var mockHttpContext = new Mock<HttpContext>();
        var authServiceMock = new Mock<IAuthenticationService>();

        mockHttpContext
            .Setup(x => x.RequestServices.GetService(typeof(IAuthenticationService)))
            .Returns(authServiceMock.Object);

        authServiceMock
            .Setup(x => x.SignInAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string>(),
                It.IsAny<System.Security.Claims.ClaimsPrincipal>(),
                It.IsAny<AuthenticationProperties>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _loginService.LoginAsync(usuarioDto, mockHttpContext.Object);

        // Assert
        Assert.IsTrue(resultado);
        authServiceMock.Verify(
            x => x.SignInAsync(
                mockHttpContext.Object,
                CookieAuthenticationDefaults.AuthenticationScheme,
                It.Is<System.Security.Claims.ClaimsPrincipal>(p =>
                    p.Claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Name && c.Value == "Juan") &&
                    p.Claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Email && c.Value == "test@ejemplo.com") &&
                    p.Claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Role && c.Value == "Admin")),
                It.Is<AuthenticationProperties>(props =>
                    props.IsPersistent == true)),
            Times.Once);
    }

    [TestMethod]
    public async Task LoginAsync_ConMultiplesRoles_DebeCrearClaimsParaCadaRol()
    {
        // Arrange
        var usuarioDto = new NearDupFinder.Interfaces.Dtos.UsuarioDto
        {
            Id = 1,
            Nombre = "Maria",
            Apellido = "Rodriguez",
            Email = "maria@ejemplo.com",
            Roles = new List<string> { "Admin", "Usuario", "Moderador" }
        };

        var mockHttpContext = new Mock<HttpContext>();
        var authServiceMock = new Mock<IAuthenticationService>();

        mockHttpContext
            .Setup(x => x.RequestServices.GetService(typeof(IAuthenticationService)))
            .Returns(authServiceMock.Object);

        authServiceMock
            .Setup(x => x.SignInAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string>(),
                It.IsAny<System.Security.Claims.ClaimsPrincipal>(),
                It.IsAny<AuthenticationProperties>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _loginService.LoginAsync(usuarioDto, mockHttpContext.Object);

        // Assert
        Assert.IsTrue(resultado);
        authServiceMock.Verify(
            x => x.SignInAsync(
                mockHttpContext.Object,
                CookieAuthenticationDefaults.AuthenticationScheme,
                It.Is<System.Security.Claims.ClaimsPrincipal>(p =>
                    p.Claims.Count(c => c.Type == System.Security.Claims.ClaimTypes.Role) == 3 &&
                    p.Claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Role && c.Value == "Admin") &&
                    p.Claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Role && c.Value == "Usuario") &&
                    p.Claims.Any(c => c.Type == System.Security.Claims.ClaimTypes.Role && c.Value == "Moderador")),
                It.IsAny<AuthenticationProperties>()),
            Times.Once);
    }

    [TestMethod]
    public async Task LoginAsync_DebeConfigurarExpiracionEn8Horas()
    {
        // Arrange
        var usuarioDto = new NearDupFinder.Interfaces.Dtos.UsuarioDto
        {
            Id = 1,
            Nombre = "Test",
            Email = "test@ejemplo.com",
            Roles = new List<string>()
        };

        var mockHttpContext = new Mock<HttpContext>();
        var authServiceMock = new Mock<IAuthenticationService>();
        var antes = DateTimeOffset.UtcNow.AddHours(8);

        mockHttpContext
            .Setup(x => x.RequestServices.GetService(typeof(IAuthenticationService)))
            .Returns(authServiceMock.Object);

        AuthenticationProperties capturedProps = null;
        authServiceMock
            .Setup(x => x.SignInAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string>(),
                It.IsAny<System.Security.Claims.ClaimsPrincipal>(),
                It.IsAny<AuthenticationProperties>()))
            .Callback<HttpContext, string, System.Security.Claims.ClaimsPrincipal, AuthenticationProperties>(
                (ctx, scheme, principal, props) => capturedProps = props)
            .Returns(Task.CompletedTask);

        // Act
        await _loginService.LoginAsync(usuarioDto, mockHttpContext.Object);

        var despues = DateTimeOffset.UtcNow.AddHours(8);

        // Assert
        Assert.IsNotNull(capturedProps);
        Assert.IsTrue(capturedProps.IsPersistent);
        Assert.IsNotNull(capturedProps.ExpiresUtc);
        Assert.IsTrue(capturedProps.ExpiresUtc >= antes.AddMinutes(-1));
        Assert.IsTrue(capturedProps.ExpiresUtc <= despues.AddMinutes(1));
    }

    [TestMethod]
    public async Task LogoutAsync_DebeEjecutarSignOutAsync()
    {
        // Arrange
        var mockHttpContext = new Mock<HttpContext>();
        var authServiceMock = new Mock<IAuthenticationService>();

        mockHttpContext
            .Setup(x => x.RequestServices.GetService(typeof(IAuthenticationService)))
            .Returns(authServiceMock.Object);

        authServiceMock
            .Setup(x => x.SignOutAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string>(),
                It.IsAny<AuthenticationProperties>()))
            .Returns(Task.CompletedTask);

        // Act
        await _loginService.LogoutAsync(mockHttpContext.Object);

        // Assert
        authServiceMock.Verify(
            x => x.SignOutAsync(
                mockHttpContext.Object,
                CookieAuthenticationDefaults.AuthenticationScheme,
                null),
            Times.Once);
    }

    [TestMethod]
    public async Task LogoutAsync_ConHttpContextValido_NoDebeArrojarExcepcion()
    {
        // Arrange
        var mockHttpContext = new Mock<HttpContext>();
        var authServiceMock = new Mock<IAuthenticationService>();

        mockHttpContext
            .Setup(x => x.RequestServices.GetService(typeof(IAuthenticationService)))
            .Returns(authServiceMock.Object);

        authServiceMock
            .Setup(x => x.SignOutAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string>(),
                It.IsAny<AuthenticationProperties>()))
            .Returns(Task.CompletedTask);

        // Act & Assert 
        await _loginService.LogoutAsync(mockHttpContext.Object);
    }
}
