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
}
