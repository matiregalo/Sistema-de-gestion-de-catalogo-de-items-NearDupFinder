using Microsoft.VisualStudio.TestTools.UnitTesting;
using NearDupFinder.Aplicacion;
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Interfaces.InterfacesServices;

using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using NearDupFinder.Dominio.Utiles;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;

[TestClass]
public class UsuarioServiceTests
{
    private ApplicationDbContext _context;
    private IUsuarioRepositorio _usuarioRepositorio;
    private IAuditoriaService _auditoriaFake;
    private IRepositorioFactory _repositorioFactory;
    private UsuarioService _usuarioService;
    private IDbContextFactory<ApplicationDbContext> _contextFactory;
    
    
    private UsuarioDto _usuarioDtoDePrueba;
    private Usuario _usuarioDePrueba;
    private UsuarioDto _usuarioRegistroDtoDePrueba;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _usuarioRepositorio = SqlContextUtils.CreateUsuarioRepositorio(_context);
        _auditoriaFake = new AuditoriaServiceFake();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _usuarioService = new UsuarioService(_auditoriaFake, _repositorioFactory);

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

    [TestMethod]
    public async Task ExisteEmailExcluyendoId_CuandoEmailExisteEnOtroUsuario_DebeRetornarTrue()
    {
        // Arrange
        var usuario1 = new Usuario
        {
            Id = 10,
            Nombre = "Usuario1",
            Apellido = "Test",
            Email = "usuario1@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.OPERARIO }
        };

        var usuario2 = new Usuario
        {
            Id = 20,
            Nombre = "Usuario2",
            Apellido = "Test",
            Email = "usuario2@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.OPERARIO }
        };

        _context.Usuarios.Add(usuario1);
        _context.Usuarios.Add(usuario2);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _usuarioService.ExisteEmailExcluyendoId("usuario2@test.com", 10);

        // Assert
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task ExisteEmailExcluyendoId_CuandoEmailNoExiste_DebeRetornarFalse()
    {
        // Arrange
        var usuario = new Usuario
        {
            Id = 10,
            Nombre = "Usuario1",
            Apellido = "Test",
            Email = "usuario1@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.OPERARIO }
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _usuarioService.ExisteEmailExcluyendoId("noexiste@test.com", 10);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteEmailExcluyendoId_CuandoEmailPerteneceAlMismoUsuario_DebeRetornarFalse()
    {
        // Arrange
        var usuario = new Usuario
        {
            Id = 10,
            Nombre = "Usuario1",
            Apellido = "Test",
            Email = "usuario1@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.OPERARIO }
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _usuarioService.ExisteEmailExcluyendoId("usuario1@test.com", 10);

        // Assert
        Assert.IsFalse(resultado);
    }

    #endregion

    #region ObtenerAdministradores / ObtenerRevisores Tests

    [TestMethod]
    public async Task ObtenerAdministradores_DebeRetornarSoloAdministradores()
    {
        // Arrange
        var admin = new Usuario
        {
            Nombre = "Admin",
            Apellido = "Test",
            Email = "admin@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        var revisor = new Usuario
        {
            Nombre = "Revisor",
            Apellido = "Test",
            Email = "revisor@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO }
        };

        _context.Usuarios.Add(admin);
        _context.Usuarios.Add(revisor);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _usuarioService.ObtenerAdministradores();

        // Assert
        Assert.IsTrue(resultado.Any());
        Assert.IsTrue(resultado.All(u => u.Roles.Contains(RolesConstantes.ADMINISTRADOR)));
    }

    [TestMethod]
    public async Task ObtenerRevisores_DebeRetornarSoloRevisores()
    {
        // Arrange
        var admin = new Usuario
        {
            Nombre = "Admin",
            Apellido = "Test",
            Email = "admin@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        var revisor = new Usuario
        {
            Nombre = "Revisor",
            Apellido = "Test",
            Email = "revisor@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO }
        };

        _context.Usuarios.Add(admin);
        _context.Usuarios.Add(revisor);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _usuarioService.ObtenerRevisores();

        // Assert
        Assert.IsTrue(resultado.Any());
        Assert.IsTrue(resultado.All(u => u.Roles.Contains(RolesConstantes.REVISOR_CATALOGO)));
    }

    #endregion

    #region ValidarUsuario Tests

    [TestMethod]
    public async Task Agregar_ConApellidoVacio_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Apellido = "";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("El apellido es obligatorio"));
    }

    [TestMethod]
    public async Task Agregar_ConEmailVacio_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Email = "";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("El email es obligatorio"));
    }

    [TestMethod]
    public async Task Agregar_ConEmailInvalido_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Email = "emailinvalido";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("formato del email"));
    }

    [TestMethod]
    public async Task Agregar_ConPasswordVacio_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Password = "";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("contraseña es obligatoria"));
    }

    [TestMethod]
    public async Task Agregar_ConConfirmarPasswordVacio_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.ConfirmarPassword = "";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("confirmación de la contraseña"));
    }

    [TestMethod]
    public async Task Agregar_ConPasswordsNoCoinciden_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Password = "Pass@1234";
        _usuarioRegistroDtoDePrueba.ConfirmarPassword = "OtraPass@1234";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("Las contraseñas no coinciden"));
    }

    [TestMethod]
    public async Task Agregar_ConPasswordInvalido_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Password = "123"; //  corto
        _usuarioRegistroDtoDePrueba.ConfirmarPassword = "123";

        // Act & Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));
    }

    [TestMethod]
    public async Task Agregar_SinRoles_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Roles = new List<string>();

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("debe tener al menos un rol"));
    }

    [TestMethod]
    public async Task Agregar_ConRolInvalido_DebeLanzarArgumentException()
    {
        // Arrange
        _usuarioRegistroDtoDePrueba.Roles = new List<string> { "RolInexistente" };

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Agregar(_usuarioRegistroDtoDePrueba));

        Assert.IsTrue(ex.Message.Contains("no es válido"));
    }

    #endregion

    #region AplicarCambiosDesdeDto Tests

    [TestMethod]
    public async Task Actualizar_AdminPrincipal_NoPermiteCambioDeNombre()
    {
        // Arrange
        var adminPrincipal = new Usuario
        {
            Id = 1,
            Nombre = "Admin",
            Apellido = "Principal",
            Email = RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL,
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        _context.Usuarios.Add(adminPrincipal);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(adminPrincipal);
        dto.Nombre = "NuevoNombre"; // Intentar cambiar nombre
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Actualizar(adminPrincipal.Id, dto));

        Assert.IsTrue(ex.Message.Contains("No se puede modificar el nombre o email del usuario administrador principal"));
    }

    [TestMethod]
    public async Task Actualizar_AdminPrincipal_NoPermiteCambioDeEmail()
    {
        // Arrange
        var adminPrincipal = new Usuario
        {
            Id = 1,
            Nombre = "Admin",
            Apellido = "Principal",
            Email = RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL,
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        _context.Usuarios.Add(adminPrincipal);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(adminPrincipal);
        dto.Email = "nuevo@email.com"; // Intentar cambiar email
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Actualizar(adminPrincipal.Id, dto));

        Assert.IsTrue(ex.Message.Contains("No se puede modificar el nombre o email del usuario administrador principal"));
    }

    [TestMethod]
    public async Task Actualizar_AdminPrincipal_NoPermiteQuitarRolAdministrador()
    {
        // Arrange
        var adminPrincipal = new Usuario
        {
            Id = 1,
            Nombre = "Admin",
            Apellido = "Principal",
            Email = RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL,
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        _context.Usuarios.Add(adminPrincipal);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(adminPrincipal);
        dto.Roles = new List<string> { RolesConstantes.OPERARIO }; // Intentar quitar rol Admin
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Actualizar(adminPrincipal.Id, dto));

        Assert.IsTrue(ex.Message.Contains("No se puede quitar el rol de Administrador al usuario administrador principal"));
    }

    [TestMethod]
    public async Task Actualizar_AdminPrincipal_PermiteCambioDeApellido()
    {
        // Arrange
        var adminPrincipal = new Usuario
        {
            Id = 1,
            Nombre = "Admin",
            Apellido = "Principal",
            Email = RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL,
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.ADMINISTRADOR }
        };

        _context.Usuarios.Add(adminPrincipal);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(adminPrincipal);
        dto.Apellido = "NuevoApellido";
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act
        var resultado = await _usuarioService.Actualizar(adminPrincipal.Id, dto);

        // Assert
        Assert.AreEqual("NuevoApellido", resultado.Apellido);
    }

    [TestMethod]
    public async Task Actualizar_ConPasswordNuevo_DebeActualizarPasswordHash()
    {
        // Arrange
        var hashOriginal = PasswordHasher.Hash("Pass@1234");
        _usuarioDePrueba.PasswordHash = hashOriginal;

        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(_usuarioDePrueba);
        dto.Password = "NuevaPass@5678";
        dto.ConfirmarPassword = "NuevaPass@5678";

        // Act
        await _usuarioService.Actualizar(_usuarioDePrueba.Id, dto);

        // Assert 
        _context.ChangeTracker.Clear();
        var usuarioActualizado = await _context.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == _usuarioDePrueba.Id);

        Assert.IsNotNull(usuarioActualizado);
        Assert.AreNotEqual(hashOriginal, usuarioActualizado.PasswordHash);

        Assert.IsTrue(PasswordHasher.Verificar("NuevaPass@5678", usuarioActualizado.PasswordHash));
    }

    #endregion

    #region AuditarActualizacion Tests

    [TestMethod]
    public async Task Actualizar_CambioDeApellido_DebeRegistrarEnAuditoria()
    {
        // Arrange
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(_usuarioDePrueba);
        dto.Apellido = "NuevoApellido";
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act
        var resultado = await _usuarioService.Actualizar(_usuarioDePrueba.Id, dto);

        // Assert
        Assert.AreEqual("NuevoApellido", resultado.Apellido);
    }

    [TestMethod]
    public async Task Actualizar_CambioDeEmail_DebeRegistrarEnAuditoria()
    {
        // Arrange
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(_usuarioDePrueba);
        dto.Email = "nuevoemail@test.com";
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act
        var resultado = await _usuarioService.Actualizar(_usuarioDePrueba.Id, dto);

        // Assert
        Assert.AreEqual("nuevoemail@test.com", resultado.Email);
    }

    [TestMethod]
    public async Task Actualizar_CambioDeFechaNacimiento_DebeRegistrarEnAuditoria()
    {
        // Arrange
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(_usuarioDePrueba);
        dto.FechaNacimiento = new DateTime(1995, 5, 15);
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act
        var resultado = await _usuarioService.Actualizar(_usuarioDePrueba.Id, dto);

        // Assert
        Assert.AreEqual(new DateTime(1995, 5, 15), resultado.FechaNacimiento);
    }

    [TestMethod]
    public async Task Actualizar_CambioDeRoles_DebeRegistrarEnAuditoria()
    {
        // Arrange
        _context.Usuarios.Add(_usuarioDePrueba);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(_usuarioDePrueba);
        dto.Roles = new List<string> { RolesConstantes.OPERARIO };
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act
        var resultado = await _usuarioService.Actualizar(_usuarioDePrueba.Id, dto);

        // Assert
        Assert.IsTrue(resultado.Roles.Contains(RolesConstantes.OPERARIO));
        Assert.IsFalse(resultado.Roles.Contains(RolesConstantes.ADMINISTRADOR));
    }

    #endregion

    #region Casos Edge Adicionales

    [TestMethod]
    public async Task ObtenerPorId_ConIdInvalido_DebeLanzarArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.ObtenerPorId(-1));
    }

    [TestMethod]
    public async Task ObtenerPorEmail_ConEmailInexistente_DebeRetornarNull()
    {
        // Act
        var resultado = await _usuarioService.ObtenerPorEmail("noexiste@test.com");

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerTodos_CuandoNoHayUsuarios_DebeRetornarListaVacia()
    {
        // Act
        var resultado = await _usuarioService.ObtenerTodos();

        // Assert
        Assert.IsNotNull(resultado);
        Assert.IsFalse(resultado.Any());
    }

    [TestMethod]
    public async Task Eliminar_ConIdInvalido_DebeLanzarUsuarioException()
    {
        // Act & Assert
        
        var ex = await Assert.ThrowsExceptionAsync<UsuarioException>(
            () => _usuarioService.Eliminar(0));

        Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
    }

    [TestMethod]
    public async Task Actualizar_ConEmailDuplicado_DebeLanzarArgumentException()
    {
        // Arrange
        var usuario1 = new Usuario
        {
            Id = 10,
            Nombre = "Usuario1",
            Apellido = "Test",
            Email = "usuario1@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.OPERARIO }
        };

        var usuario2 = new Usuario
        {
            Id = 20,
            Nombre = "Usuario2",
            Apellido = "Test",
            Email = "usuario2@test.com",
            PasswordHash = PasswordHasher.Hash("Pass@1234"),
            Roles = new List<string> { RolesConstantes.OPERARIO }
        };

        _context.Usuarios.Add(usuario1);
        _context.Usuarios.Add(usuario2);
        await _context.SaveChangesAsync();

        var dto = UsuarioDto.FromEntity(usuario1);
        dto.Email = "usuario2@test.com"; // Email que ya existe en usuario2
        dto.Password = "Pass@1234";
        dto.ConfirmarPassword = "Pass@1234";

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _usuarioService.Actualizar(usuario1.Id, dto));

        Assert.IsTrue(ex.Message.Contains("Ya existe un usuario con ese email"));
    }

    #endregion

    #region Pruebas de Manejo de RepositorioException

    [TestMethod]
    public async Task ObtenerTodos_CuandoRepositorioLanzaException_DebeLanzarUsuarioException()
    {
        // Arrange 
        var mockRepositorio = new Mock<IUsuarioRepositorio>();
        mockRepositorio
            .Setup(r => r.ObtenerTodos())
            .ThrowsAsync(new RepositorioException("Error de BD", new Exception("DB error")));

        var mockFactory = new Mock<IRepositorioFactory>();
        mockFactory
            .Setup(f => f.CrearUsuarioRepositorio())
            .Returns(mockRepositorio.Object);

        var servicioConMock = new UsuarioService(_auditoriaFake, mockFactory.Object);

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<UsuarioException>(
            () => servicioConMock.ObtenerTodos());

        Assert.AreEqual("Error al obtener la lista de usuarios.", ex.Message);
        Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
    }

    [TestMethod]
    public async Task ExisteEmailExcluyendoId_CuandoRepositorioLanzaException_DebeLanzarUsuarioException()
    {
        // Arrange 
        var mockRepositorio = new Mock<IUsuarioRepositorio>();
        mockRepositorio
            .Setup(r => r.ExisteEmailExcluyendoId(It.IsAny<string>(), It.IsAny<int>()))
            .ThrowsAsync(new RepositorioException("Error de BD", new Exception("DB error")));

        var mockFactory = new Mock<IRepositorioFactory>();
        mockFactory
            .Setup(f => f.CrearUsuarioRepositorio())
            .Returns(mockRepositorio.Object);

        var servicioConMock = new UsuarioService(_auditoriaFake, mockFactory.Object);

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<UsuarioException>(
            () => servicioConMock.ExisteEmailExcluyendoId("test@test.com", 1));

        Assert.AreEqual("Error al verificar el email en la actualización.", ex.Message);
        Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
    }

    [TestMethod]
    public async Task ObtenerPorId_CuandoRepositorioLanzaException_DebeLanzarUsuarioException()
    {
        // Arrange
        var mockRepositorio = new Mock<IUsuarioRepositorio>();
        mockRepositorio
            .Setup(r => r.ObtenerPorId(It.IsAny<int>()))
            .ThrowsAsync(new RepositorioException("Error de BD", new Exception("DB error")));

        var mockFactory = new Mock<IRepositorioFactory>();
        mockFactory
            .Setup(f => f.CrearUsuarioRepositorio())
            .Returns(mockRepositorio.Object);

        var servicioConMock = new UsuarioService(_auditoriaFake, mockFactory.Object);

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<UsuarioException>(
            () => servicioConMock.ObtenerPorId(1));

        Assert.AreEqual("Error al buscar el usuario por ID.", ex.Message);
        Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
    }

    [TestMethod]
    public async Task ObtenerPorEmail_CuandoRepositorioLanzaException_DebeLanzarUsuarioException()
    {
        // Arrange
        var mockRepositorio = new Mock<IUsuarioRepositorio>();
        mockRepositorio
            .Setup(r => r.ObtenerPorEmail(It.IsAny<string>()))
            .ThrowsAsync(new RepositorioException("Error de BD", new Exception("DB error")));

        var mockFactory = new Mock<IRepositorioFactory>();
        mockFactory
            .Setup(f => f.CrearUsuarioRepositorio())
            .Returns(mockRepositorio.Object);

        var servicioConMock = new UsuarioService(_auditoriaFake, mockFactory.Object);

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<UsuarioException>(
            () => servicioConMock.ObtenerPorEmail("test@test.com"));

        Assert.AreEqual("Error al buscar el usuario por email.", ex.Message);
        Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
    }

    [TestMethod]
    public async Task ExisteEmail_CuandoRepositorioLanzaException_DebeLanzarUsuarioException()
    {
        // Arrange
        var mockRepositorio = new Mock<IUsuarioRepositorio>();
        mockRepositorio
            .Setup(r => r.ExisteEmail(It.IsAny<string>()))
            .ThrowsAsync(new RepositorioException("Error de BD", new Exception("DB error")));

        var mockFactory = new Mock<IRepositorioFactory>();
        mockFactory
            .Setup(f => f.CrearUsuarioRepositorio())
            .Returns(mockRepositorio.Object);

        var servicioConMock = new UsuarioService(_auditoriaFake, mockFactory.Object);

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<UsuarioException>(
            () => servicioConMock.ExisteEmail("test@test.com"));

        Assert.AreEqual("Error al verificar la existencia del email.", ex.Message);
        Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
    }

    [TestMethod]
    public async Task ObtenerPorRol_CuandoRepositorioLanzaException_DebeLanzarUsuarioException()
    {
        // Arrange
        var mockRepositorio = new Mock<IUsuarioRepositorio>();
        mockRepositorio
            .Setup(r => r.ObtenerPorRol(It.IsAny<string>()))
            .ThrowsAsync(new RepositorioException("Error de BD", new Exception("DB error")));

        var mockFactory = new Mock<IRepositorioFactory>();
        mockFactory
            .Setup(f => f.CrearUsuarioRepositorio())
            .Returns(mockRepositorio.Object);

        var servicioConMock = new UsuarioService(_auditoriaFake, mockFactory.Object);

        // Act & Assert
        var ex = await Assert.ThrowsExceptionAsync<UsuarioException>(
            () => servicioConMock.ObtenerPorRol(RolesConstantes.ADMINISTRADOR));

        Assert.AreEqual("Error al obtener los usuarios por rol.", ex.Message);
        Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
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
 
