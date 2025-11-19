using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Test.Context;

[TestClass]
public class UsuariosEnMemoriaRepositoryTest
{
    private ApplicationDbContext _context;
    private IUsuarioRepositorio _usuarioRepositorio;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _usuarioRepositorio = SqlContextUtils.CreateUsuarioRepositorio(_context);

        _context.Usuarios.AddRange(
            new Usuario { Id = 1, Email = "ADMIN@gmail.com", Nombre = "Admin", Apellido = "GOL", PasswordHash = "hash", Roles = new List<string>{ RolesConstantes.ADMINISTRADOR } },
            new Usuario { Id = 2, Email = "user@gmail.com", Nombre = "User", Apellido = "HOL" ,PasswordHash = "hash", Roles = new List<string>{ RolesConstantes.REVISOR_CATALOGO } }
        );
        _context.SaveChanges();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public async Task Constructor_DebeInicializar_ConDosUsuarios()
    {
        var usuarios = await _usuarioRepositorio.ObtenerTodos();
        Assert.IsNotNull(usuarios);
        Assert.AreEqual(2, usuarios.Count());
    }

    [TestMethod]
    public async Task ObtenerPorId_ConIdExistente_DebeRetornarUsuarioCorrecto()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorId(1);
        Assert.IsNotNull(usuario);
        Assert.AreEqual(1, usuario.Id);
        Assert.AreEqual("ADMIN@gmail.com", usuario.Email);
    }

    [TestMethod]
    public async Task ObtenerPorId_ConIdInexistente_DebeRetornarNull()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorId(99);
        Assert.IsNull(usuario);
    }

    [TestMethod]
    public async Task ObtenerPorEmail_ConEmailExistenteCaseInsensitive_DebeRetornarUsuario()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorEmail("ADMIN@gmail.com");
        Assert.IsNotNull(usuario);
        Assert.AreEqual(1, usuario.Id);
    }

    [TestMethod]
    public async Task Agregar_UsuarioNuevo_DebeIncrementarConteoYAsignarId()
    {
        var nuevoUsuario = new Usuario { Email = "nuevo@test.com", Nombre = "Nuevo", Apellido = "nuevo" ,PasswordHash = "hash" };

        var usuarioAgregado = await _usuarioRepositorio.Agregar(nuevoUsuario);
        var todosLosUsuarios = await _usuarioRepositorio.ObtenerTodos();

        Assert.IsNotNull(usuarioAgregado);
        Assert.AreEqual(3, usuarioAgregado.Id);
        Assert.AreEqual(3, todosLosUsuarios.Count());
    }

    [TestMethod]
    public async Task Actualizar_ConUsuarioExistente_DebeModificarDatos()
    {
        var usuarioParaActualizar = await _usuarioRepositorio.ObtenerPorId(1);
        usuarioParaActualizar.Nombre = "Nombre actualizado";

        var actualizado = await _usuarioRepositorio.Actualizar(usuarioParaActualizar);
        var usuarioActualizado = await _usuarioRepositorio.ObtenerPorId(1);

        Assert.IsNotNull(usuarioActualizado);
        Assert.AreEqual("Nombre actualizado", usuarioActualizado.Nombre);
    }

    [TestMethod]
    public async Task Actualizar_ConUsuarioInexistente_DebeLanzarItemNotFoundException()
    {
        var usuarioInexistente = new Usuario { Id = 99, Email = "noexiste@test.com" };

        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _usuarioRepositorio.Actualizar(usuarioInexistente);
        });
    }

    [TestMethod]
    public async Task Eliminar_ConIdExistente_DebeRetornarTrueYQuitarUsuario()
    {
        var resultado = await _usuarioRepositorio.Eliminar(1);
        var usuarioEliminado = await _usuarioRepositorio.ObtenerPorId(1);
        var conteoFinal = (await _usuarioRepositorio.ObtenerTodos()).Count();

        Assert.IsTrue(resultado);
        Assert.IsNull(usuarioEliminado);
        Assert.AreEqual(1, conteoFinal);
    }

    [TestMethod]
    public async Task Eliminar_ConIdInexistente_DebeLanzarItemNotFoundException()
    {
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _usuarioRepositorio.Eliminar(99);
        });
    }

    [TestMethod]
    public async Task ExisteEmailExcluyendoId_CuandoEmailNoCoincide_DebeRetornarFalse()
    {
        var existe = await _usuarioRepositorio.ExisteEmailExcluyendoId("admin@gmail.com", 1);
        Assert.IsFalse(existe);
    }

    [TestMethod]
    public async Task ExisteEmailExcluyendoId_CuandoEmailCoincideConOtroId_DebeRetornarTrue()
    {
        await _usuarioRepositorio.Agregar(new Usuario { Email = "admin@gmail.com", Nombre = "Clon",  Apellido = "Nuevo", PasswordHash = "hash" });
        var existe = await _usuarioRepositorio.ExisteEmailExcluyendoId("admin@gmail.com", 1);
        Assert.IsTrue(existe);
    }

    [TestMethod]
    public async Task ExisteEmail_ConEmailExistente_DebeRetornarTrue()
    {
        var existe = await _usuarioRepositorio.ExisteEmail("user@gmail.com");
        Assert.IsTrue(existe);
    }

    [TestMethod]
    public async Task ExisteEmail_ConEmailInexistente_DebeRetornarFalse()
    {
        var existe = await _usuarioRepositorio.ExisteEmail("noexiste@dominio.com");
        Assert.IsFalse(existe);
    }

    [TestMethod]
    public async Task ObtenerPorRol_ConRolExistente_DebeRetornarUsuariosCorrectos()
    {
        var usuariosConRol = await _usuarioRepositorio.ObtenerPorRol(RolesConstantes.ADMINISTRADOR);
        Assert.IsNotNull(usuariosConRol);
        Assert.AreEqual(1, usuariosConRol.Count());
        Assert.AreEqual("ADMIN@gmail.com", usuariosConRol.First().Email);
    }

    [TestMethod]
    public async Task ObtenerPorRol_ConRolInexistente_DebeRetornarListaVacia()
    {
        var usuariosConRol = await _usuarioRepositorio.ObtenerPorRol("ROL_QUE_NO_EXISTE");
        Assert.IsNotNull(usuariosConRol);
        Assert.AreEqual(0, usuariosConRol.Count());
    }

    [TestMethod]
    public async Task Agregar_UsuarioValido_RetornaUsuarioConId()
    {
        var nuevoUsuario = new Usuario
        {
            Email = "nuevo@test.com",
            Nombre = "Nuevo",
            Apellido = "Usuario",
            PasswordHash = "hash123",
            Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO }
        };

        var resultado = await _usuarioRepositorio.Agregar(nuevoUsuario);

        Assert.IsNotNull(resultado);
        Assert.IsTrue(resultado.Id > 0);
        Assert.AreEqual("nuevo@test.com", resultado.Email);
        Assert.AreEqual("Nuevo", resultado.Nombre);
    }

    [TestMethod]
    public async Task Agregar_UsuarioYVerificar_SeGuardaEnBaseDeDatos()
    {
        var nuevoUsuario = new Usuario
        {
            Email = "test@example.com",
            Nombre = "Test",
            Apellido = "User",
            PasswordHash = "hash456"
        };

        var usuarioAgregado = await _usuarioRepositorio.Agregar(nuevoUsuario);
        var usuarioObtenido = await _usuarioRepositorio.ObtenerPorId(usuarioAgregado.Id);

        Assert.IsNotNull(usuarioObtenido);
        Assert.AreEqual(usuarioAgregado.Id, usuarioObtenido.Id);
        Assert.AreEqual("test@example.com", usuarioObtenido.Email);
    }

    [TestMethod]
    public async Task Actualizar_CambioDeEmail_ActualizaCorrectamente()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorId(1);
        var emailOriginal = usuario.Email;
        usuario.Email = "nuevo_email@test.com";

        var actualizado = await _usuarioRepositorio.Actualizar(usuario);
        var verificacion = await _usuarioRepositorio.ObtenerPorId(1);

        Assert.IsNotNull(actualizado);
        Assert.AreEqual("nuevo_email@test.com", verificacion.Email);
        Assert.AreNotEqual(emailOriginal, verificacion.Email);
    }

    [TestMethod]
    public async Task Actualizar_CambioDeNombreYApellido_ActualizaCorrectamente()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorId(2);
        usuario.Nombre = "Nombre Modificado";
        usuario.Apellido = "Apellido Modificado";

        var actualizado = await _usuarioRepositorio.Actualizar(usuario);
        var verificacion = await _usuarioRepositorio.ObtenerPorId(2);

        Assert.AreEqual("Nombre Modificado", verificacion.Nombre);
        Assert.AreEqual("Apellido Modificado", verificacion.Apellido);
    }

    [TestMethod]
    public async Task Actualizar_CambioDeRoles_ActualizaCorrectamente()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorId(1);
        usuario.Roles = new List<string> { RolesConstantes.ADMINISTRADOR, RolesConstantes.REVISOR_CATALOGO };

        var actualizado = await _usuarioRepositorio.Actualizar(usuario);
        var verificacion = await _usuarioRepositorio.ObtenerPorId(1);

        Assert.AreEqual(2, verificacion.Roles.Count);
        Assert.IsTrue(verificacion.Roles.Contains(RolesConstantes.ADMINISTRADOR));
        Assert.IsTrue(verificacion.Roles.Contains(RolesConstantes.REVISOR_CATALOGO));
    }

    [TestMethod]
    public async Task Actualizar_UsuarioConMismoId_RetornaUsuarioActualizado()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorId(1);
        var nombreOriginal = usuario.Nombre;
        usuario.Nombre = "Nombre Cambiado";

        var resultado = await _usuarioRepositorio.Actualizar(usuario);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Id);
        Assert.AreEqual("Nombre Cambiado", resultado.Nombre);
        Assert.AreNotEqual(nombreOriginal, resultado.Nombre);
    }

    [TestMethod]
    public async Task Eliminar_UsuarioExistente_RetornaTrue()
    {
        var resultado = await _usuarioRepositorio.Eliminar(2);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task Eliminar_VerificarEliminacion_UsuarioNoSeEncuentra()
    {
        await _usuarioRepositorio.Eliminar(1);
        var usuarioBuscado = await _usuarioRepositorio.ObtenerPorId(1);

        Assert.IsNull(usuarioBuscado);
    }

    [TestMethod]
    public async Task Eliminar_UsuarioYVerificarConteo_ReduceElTotal()
    {
        var conteoInicial = (await _usuarioRepositorio.ObtenerTodos()).Count();

        await _usuarioRepositorio.Eliminar(1);

        var conteoFinal = (await _usuarioRepositorio.ObtenerTodos()).Count();

        Assert.AreEqual(conteoInicial - 1, conteoFinal);
    }

    [TestMethod]
    public async Task ObtenerPorEmail_EmailNoExistente_RetornaNull()
    {
        var usuario = await _usuarioRepositorio.ObtenerPorEmail("noexiste@test.com");

        Assert.IsNull(usuario);
    }

    [TestMethod]
    public async Task ObtenerTodos_ConUsuariosEnBD_RetornaListaCompleta()
    {
        var usuarios = await _usuarioRepositorio.ObtenerTodos();

        Assert.IsNotNull(usuarios);
        Assert.IsTrue(usuarios.Count() >= 2);
    }

    [TestMethod]
    public async Task Agregar_VariosUsuarios_TodosSeAgreganCorrectamente()
    {
        var usuario1 = new Usuario
        {
            Email = "user1@test.com",
            Nombre = "User1",
            Apellido = "Test1",
            PasswordHash = "hash1"
        };
        var usuario2 = new Usuario
        {
            Email = "user2@test.com",
            Nombre = "User2",
            Apellido = "Test2",
            PasswordHash = "hash2"
        };

        await _usuarioRepositorio.Agregar(usuario1);
        await _usuarioRepositorio.Agregar(usuario2);

        var todos = await _usuarioRepositorio.ObtenerTodos();
        Assert.AreEqual(4, todos.Count());
    }

    [TestMethod]
    public async Task ExisteEmail_VerificaDespuesDeAgregar_RetornaTrue()
    {
        var nuevoUsuario = new Usuario
        {
            Email = "verificar@test.com",
            Nombre = "Verificar",
            Apellido = "Test",
            PasswordHash = "hash"
        };

        await _usuarioRepositorio.Agregar(nuevoUsuario);
        var existe = await _usuarioRepositorio.ExisteEmail("verificar@test.com");

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public async Task ExisteEmailExcluyendoId_ConEmailDiferente_RetornaFalse()
    {
        var existe = await _usuarioRepositorio.ExisteEmailExcluyendoId("otro_email@test.com", 1);

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public async Task ObtenerPorRol_ConVariosUsuariosMismoRol_RetornaTodos()
    {
        var usuario1 = new Usuario
        {
            Email = "revisor1@test.com",
            Nombre = "Revisor1",
            Apellido = "Test",
            PasswordHash = "hash",
            Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO }
        };
        var usuario2 = new Usuario
        {
            Email = "revisor2@test.com",
            Nombre = "Revisor2",
            Apellido = "Test",
            PasswordHash = "hash",
            Roles = new List<string> { RolesConstantes.REVISOR_CATALOGO }
        };

        await _usuarioRepositorio.Agregar(usuario1);
        await _usuarioRepositorio.Agregar(usuario2);

        var revisores = await _usuarioRepositorio.ObtenerPorRol(RolesConstantes.REVISOR_CATALOGO);

        Assert.AreEqual(3, revisores.Count()); 
    }
}
