
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using  NearDupFinder.Interfaces.InterfacesServices;

using NearDupFinder.Dominio.Utiles;
using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace NearDupFinder.Aplicacion.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepositorio _repositorio;
    private readonly IAuditoriaService _auditoriaService;

    public UsuarioService(IAuditoriaService auditoriaService,IRepositorioFactory fabrica)
    {
        _auditoriaService = auditoriaService;
        _repositorio = fabrica.CrearUsuarioRepositorio();
    }

    #region Métodos Públicos 

    public async Task<IEnumerable<UsuarioDto>> ObtenerTodos()
    {
        try
        {
            var usuarios = await _repositorio.ObtenerTodos();
            return usuarios.Select(UsuarioToUsuarioDTO).ToList();
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al obtener la lista de usuarios.", ex);
        }
    }
    public async Task<UsuarioDto?> ObtenerPorId(int id)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("El ID de usuario no es válido.");

            var usuario = await _repositorio.ObtenerPorId(id);
            
            return usuario == null ? null : UsuarioToUsuarioDTO(usuario);
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al buscar el usuario por ID.", ex);
        }
    }
    public async Task<UsuarioDto?> ObtenerPorEmail(string email)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email no puede estar vacío.");

            var usuario = await _repositorio.ObtenerPorEmail(email.Trim());
            return usuario == null ? null : UsuarioToUsuarioDTO(usuario);
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al buscar el usuario por email.", ex);
        }
    }
    public async Task<UsuarioDto> Agregar(UsuarioDto dto)
    {
        try
        {
            await ValidarUsuario(dto);
            
            var nuevoUsuario = new Usuario
            {
                Id = 0,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Email = dto.Email.Trim(),
                FechaNacimiento = dto.FechaNacimiento
            };
            
            nuevoUsuario.PasswordHash = PasswordHasher.Hash(dto.Password);
            nuevoUsuario.Roles = dto.Roles;

            var usuarioCreado = await _repositorio.Agregar(nuevoUsuario);
            
            await AuditarCreacion(usuarioCreado);

            return UsuarioToUsuarioDTO(usuarioCreado);
        }
        catch (ArgumentException ex)
        {
            throw;
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("No se pudo crear el usuario debido a un error de base de datos.", ex);
        } 
        catch (Exception ex)
        {
            throw new UsuarioException("Error inesperado al crear el usuario.", ex);
        }
    }
    public async Task<UsuarioDto> Actualizar(int id, UsuarioDto dto)
    {
        try
        {
            var usuarioOriginal = await _repositorio.ObtenerPorId(id);

            if (usuarioOriginal == null)
                throw new UsuarioException("Usuario no encontrado.",null);

            var estadoPrevioLog = UsuarioToUsuarioDTO(usuarioOriginal);
            
            await ValidarUsuario(dto);
            
            AplicarCambiosDesdeDto(usuarioOriginal, dto); 
            
            var usuarioEditado = await _repositorio.Actualizar(usuarioOriginal);
            
            await AuditarActualizacion(estadoPrevioLog, usuarioEditado);

            return UsuarioToUsuarioDTO(usuarioEditado);
        }
        catch (ArgumentException ex)
        {
            throw;
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al actualizar el usuario en la base de datos.", ex);
        }
        catch (Exception ex)
        {
            throw new UsuarioException("Error inesperado al actualizar el usuario.", ex);
        }
    }
    public async Task<bool> Eliminar(int id)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("El ID no es válido.");

            var usuario = await _repositorio.ObtenerPorId(id);
            if (usuario == null)
                return false;

            if (usuario.Email.Equals(RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL, StringComparison.OrdinalIgnoreCase))
                throw new UsuarioException("No se puede eliminar al usuario administrador principal.", null);

            var eliminado = await _repositorio.Eliminar(id);

            if (eliminado)
                await AuditarEliminacion(usuario);

            return eliminado;
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al eliminar el usuario en la base de datos.", ex);
        }
        catch (Exception ex)
        {
            throw new UsuarioException("Error inesperado al eliminar el usuario.", ex);
        }
    }
    public async Task<bool> ExisteEmail(string email)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return await _repositorio.ExisteEmail(email.Trim());
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al verificar la existencia del email.", ex);
        }
    }
    public async Task<bool> ExisteEmailExcluyendoId(string email, int idExcluir)
    {
        try
        {
            return await _repositorio.ExisteEmailExcluyendoId(email, idExcluir);
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al verificar el email en la actualización.", ex);
        }
    }
    public async Task<IEnumerable<UsuarioDto>> ObtenerPorRol(string rol)
    {
        if (string.IsNullOrWhiteSpace(rol))
            return Enumerable.Empty<UsuarioDto>();
        
        try
        {
            var usuarios = await _repositorio.ObtenerPorRol(rol);
            return usuarios.Select(UsuarioToUsuarioDTO).ToList();
        }
        catch (RepositorioException ex)
        {
            throw new UsuarioException("Error al obtener los usuarios por rol.", ex);
        }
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
            Roles = usuario.Roles
        };
    }

    private void AplicarCambiosDesdeDto(Usuario entidad, UsuarioDto dto)
    {
        if (entidad.Email.Equals(RolesConstantes.ADMINISTRADOR_PRINCIPAL_EMAIL, StringComparison.OrdinalIgnoreCase))
        {
            if (entidad.Nombre != dto.Nombre || !entidad.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("No se puede modificar el nombre o email del usuario administrador principal.");
            }
            
            if (dto.Roles == null || !dto.Roles.Contains(RolesConstantes.ADMINISTRADOR))
            {
                throw new ArgumentException("No se puede quitar el rol de Administrador al usuario administrador principal.");
            }
        }

        entidad.Nombre = dto.Nombre;
        entidad.Apellido = dto.Apellido;
        entidad.Email = dto.Email.Trim();
        entidad.FechaNacimiento = dto.FechaNacimiento;
        entidad.Roles = dto.Roles;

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

        var rolesOriginales = string.Join(", ", original.Roles.OrderBy(r => r));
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
    private async Task ValidarUsuario(UsuarioDto usuario)
    {
        var errores = new List<string>();
        
        if (string.IsNullOrWhiteSpace(usuario.Nombre)) 
            errores.Add("El nombre es obligatorio.");
        
        if (string.IsNullOrWhiteSpace(usuario.Apellido)) 
            errores.Add("El apellido es obligatorio.");
        
        if (string.IsNullOrWhiteSpace(usuario.Email)) 
            errores.Add("El email es obligatorio.");
        
        if (!Validador.IsEmailValido(usuario.Email)) 
            errores.Add("El formato del email no es válido.");
        
        if (string.IsNullOrWhiteSpace(usuario.Password)) 
            errores.Add("La contraseña es obligatoria.");

        if (string.IsNullOrWhiteSpace(usuario.ConfirmarPassword))
            errores.Add("La confirmación de la contraseña es obligatoria.");
 
        if (!string.IsNullOrWhiteSpace(usuario.Password) && 
            !string.IsNullOrWhiteSpace(usuario.ConfirmarPassword) && 
            usuario.Password != usuario.ConfirmarPassword)
        {
            errores.Add("Las contraseñas no coinciden.");
        }
          
        
        if (!string.IsNullOrWhiteSpace(usuario.Password))
            errores.AddRange(Validador.IsPasswordValido(usuario.Password));
        
        if (usuario.Id == 0)
        {
            if (await _repositorio.ExisteEmail(usuario.Email)) 
                errores.Add("Ya existe un usuario con ese email.");
        }
        else
        {
            if (await _repositorio.ExisteEmailExcluyendoId(usuario.Email,usuario.Id)) 
                errores.Add("Ya existe un usuario con ese email.");
        }
      
        
        if (usuario.Roles?.Any() != true) 
            errores.Add("El usuario debe tener al menos un rol asignado.");
        
        foreach (var rol in usuario.Roles)
        {
            if (!RolesConstantes.TodosLosRoles.Contains(rol)) 
                errores.Add($"El rol '{rol}' no es válido.");
        }
        
        if (errores.Any())
            throw new ArgumentException(string.Join("\n", errores));
    }

 
    #endregion
}