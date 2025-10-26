
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Aplicacion.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepositorio _repositorio;
    private readonly IAuditoriaService _auditoriaService;

    public UsuarioService(IUsuarioRepositorio repositorio, IAuditoriaService auditoriaService)
    {
        _repositorio = repositorio;
        _auditoriaService = auditoriaService;
    }

    #region Métodos Públicos (Consumidos por la capa Web/API)

    public async Task<IEnumerable<UsuarioDto>> ObtenerTodos()
    {
        var usuarios = await _repositorio.ObtenerTodos();
        var lista=new List<UsuarioDto>();
        
        foreach (var usuario in usuarios)
        {
             lista.Add(UsuarioToUsuarioDTO(usuario));
        }
        
        return lista;
    }

    public async Task<UsuarioDto?> ObtenerPorId(int id)
    {
        if (id <= 0) 
            return null;
        
        var usuario = await _repositorio.ObtenerPorId(id);
        
        return usuario == null ? null : UsuarioToUsuarioDTO(usuario);
    }

    public async Task<UsuarioDto?> ObtenerPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) 
            return null;
        
        var usuario = await _repositorio.ObtenerPorEmail(email.Trim());
        
        return usuario == null ? null : UsuarioToUsuarioDTO(usuario);
    }

    public async Task<UsuarioDto> Agregar(UsuarioRegistroDto dto)
    {
        // Mapeo DTO de entrada a usuario dominio
        var nuevoUsuario = new Usuario(0, dto.Nombre, dto.Apellido, dto.Email.Trim(), dto.FechaNacimiento);
        nuevoUsuario.PasswordHash = PasswordHasher.Hash(dto.Password);
        nuevoUsuario.Roles = dto.Roles;

        // validar entidad 
        await ValidarUsuarioParaCreacion(nuevoUsuario);

        // guardo entidad a traves del repositorio
        var usuarioCreado = await _repositorio.Agregar(nuevoUsuario);

        // registro la  auditoría
        await AuditarCreacion(usuarioCreado);

        // devuelve dto seguro 
        return UsuarioToUsuarioDTO(usuarioCreado);
    }

    public async Task<UsuarioDto> Actualizar(int id, UsuarioDto dto)
    {
        var usuarioOriginal = await _repositorio.ObtenerPorId(id);
        
        if (usuarioOriginal == null)
        {
            throw new InvalidOperationException("Usuario no encontrado.");
        }
       
        var estadoPrevioLog = UsuarioToUsuarioDTO(usuarioOriginal);
        
        AplicarCambiosDesdeDto(usuarioOriginal, dto);
      
        await ValidarUsuarioParaActualizacion(usuarioOriginal);
       
        var usuarioEditado = await _repositorio.Actualizar(usuarioOriginal);
      
        await AuditarActualizacion(estadoPrevioLog, usuarioEditado);
      
        return UsuarioToUsuarioDTO(usuarioEditado);
    }

    public async Task<bool> Eliminar(int id)
    {
        if (id <= 0) 
            return false;

        var usuario = await _repositorio.ObtenerPorId(id);
        
        if (usuario == null) 
            return false;

        if (usuario.Email.Equals(RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL, StringComparison.OrdinalIgnoreCase))
        {
            throw new Exception("No se puede eliminar al usuario administrador principal del sistema.");
        }

        var eliminado = await _repositorio.Eliminar(id);

        if (eliminado)
        {
            await AuditarEliminacion(usuario);
        }
        return eliminado;
    }

    public async Task<bool> ExisteEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) 
            return false;
        
        return await _repositorio.ExisteEmail(email.Trim());
    }

    public async Task<bool> ExisteEmailExcluyendoId(string email, int idExcluir)
    {
        return await _repositorio.ExisteEmailExcluyendoId(email, idExcluir);
    }

    public async Task<IEnumerable<UsuarioDto>> ObtenerPorRol(string rol)
    {
        var usuarios = await _repositorio.ObtenerPorRol(rol);
       
        var lista=new List<UsuarioDto>();
        
        foreach (var usuario in usuarios)
        {
            lista.Add(UsuarioToUsuarioDTO(usuario));
        }
        
        return lista;
    }
    
    public async Task<IEnumerable<UsuarioDto>> ObtenerAdministradores()
    {
        return await ObtenerPorRol(RolesConstantes.ADMINISTRADOR);
    }
    
    public async Task<IEnumerable<UsuarioDto>> ObtenerRevisores()
    {
        return await ObtenerPorRol(RolesConstantes.REVISOR_CATALOGO);
    }

    #endregion

    #region Metodos auxiliares

    private UsuarioDto UsuarioToUsuarioDTO(Usuario usuario)
    {
        return new UsuarioDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            FechaNacimiento = usuario.FechaNacimiento,
            RolesSeleccionados = usuario.Roles
        };
    }

    private void AplicarCambiosDesdeDto(Usuario entidad, UsuarioDto dto)
    {
        if (entidad.Email.Equals(RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL, StringComparison.OrdinalIgnoreCase))
        {
            if (entidad.Nombre != dto.Nombre || entidad.Apellido != dto.Apellido || !entidad.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                throw new UsuarioException("No se puede modificar el nombre, apellido o email del usuario administrador principal.");
            }
        }

        entidad.Nombre = dto.Nombre;
        entidad.Apellido = dto.Apellido;
        entidad.Email = dto.Email.Trim();
        entidad.FechaNacimiento = dto.FechaNacimiento;
        entidad.Roles = dto.RolesSeleccionados;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            entidad.PasswordHash = PasswordHasher.Hash(dto.Password);
        }
    } 
    private async Task AuditarCreacion(Usuario usuario)
    {
        var rolesAsignados = string.Join(", ", usuario.Roles);
        await _auditoriaService.LogAccion(
            accion: $"Alta de usuario: {usuario.Email}",
            detalles: $"Se creó el usuario {usuario.Nombre} {usuario.Apellido} con ID {usuario.Id} y roles [{rolesAsignados}]."
        );
    }
    private async Task AuditarActualizacion(UsuarioDto original, Usuario actualizado)
    {
        var detallesLog = new System.Text.StringBuilder();

        if (original.Nombre != actualizado.Nombre)
            detallesLog.AppendLine($"  - Nombre cambiado de '{original.Nombre}' a '{actualizado.Nombre}'.");
       
        if (original.Apellido != actualizado.Apellido) 
            detallesLog.AppendLine($"  - Apellido cambiado de '{original.Apellido}' a '{actualizado.Apellido}'.");
       
        if (original.Email != actualizado.Email) 
            detallesLog.AppendLine($"  - Email cambiado de '{original.Email}' a '{actualizado.Email}'.");
        
        if (original.FechaNacimiento.Date != actualizado.FechaNacimiento.Date) 
            detallesLog.AppendLine($"  - Fecha de Nacimiento cambiada de '{original.FechaNacimiento:dd/MM/yyyy}' a '{actualizado.FechaNacimiento:dd/MM/yyyy}'.");

        var rolesOriginales = string.Join(", ", original.RolesSeleccionados.OrderBy(r => r));
        var rolesNuevos = string.Join(", ", actualizado.Roles.OrderBy(r => r));
      
        if (rolesOriginales != rolesNuevos) 
            detallesLog.AppendLine($"  - Roles cambiados de [{rolesOriginales}] a [{rolesNuevos}].");
        
        if (detallesLog.Length > 0)
        {
            await _auditoriaService.LogAccion(
                accion: $"Edición de usuario: {actualizado.Email}",
                detalles: "Se detectaron los siguientes cambios:\n" + detallesLog.ToString()
            );
        }
    }
    private async Task AuditarEliminacion(Usuario usuario)
    {
        var rolesDelUsuario = string.Join(", ", usuario.Roles);
        await _auditoriaService.LogAccion(
            accion: $"Baja de usuario: {usuario.Email}",
            detalles: $"Se eliminó al usuario: {usuario.Nombre} {usuario.Apellido} (ID: {usuario.Id}) con roles [{rolesDelUsuario}]."
        );
    } 

    private async Task ValidarUsuarioParaCreacion(Usuario usuario)
    {
        ValidarDatosBasicos(usuario);
        
        if (string.IsNullOrWhiteSpace(usuario.PasswordHash)) 
            throw new ArgumentException("La contraseña es obligatoria.");
        
        if (await _repositorio.ExisteEmail(usuario.Email)) 
            throw new InvalidOperationException("Ya existe un usuario con ese email.");
        
        ValidarRoles(usuario);
    }

    private async Task ValidarUsuarioParaActualizacion(Usuario usuario)
    {
        ValidarDatosBasicos(usuario);
        
        if (await _repositorio.ExisteEmailExcluyendoId(usuario.Email, usuario.Id)) 
            throw new InvalidOperationException("Ya existe otro usuario con ese email.");
        
        ValidarRoles(usuario);
    }

    private static void ValidarDatosBasicos(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Nombre)) 
            throw new ArgumentException("El nombre es obligatorio.");
        
        if (string.IsNullOrWhiteSpace(usuario.Apellido)) 
            throw new ArgumentException("El apellido es obligatorio.");
        
        if (string.IsNullOrWhiteSpace(usuario.Email)) 
            throw new ArgumentException("El email es obligatorio.");
        
        if (!Validador.IsEmailValido(usuario.Email)) 
            throw new ArgumentException("El formato del email no es válido.");
    }
    
    private static void ValidarRoles(Usuario usuario)
    {
        if (usuario.Roles?.Any() != true) 
            throw new ArgumentException("El usuario debe tener al menos un rol asignado.");
        
        foreach (var rol in usuario.Roles)
        {
            if (!RolesConstantes.TodosLosRoles.Contains(rol)) 
                throw new ArgumentException($"El rol '{rol}' no es válido.");
        }
    }

    #endregion
}