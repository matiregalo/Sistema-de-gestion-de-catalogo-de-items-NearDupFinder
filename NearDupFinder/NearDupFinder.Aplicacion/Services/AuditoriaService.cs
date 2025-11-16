using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Interfaces.InterfacesRepositorios;


namespace NearDupFinder.Aplicacion.Services;

 
public class AuditoriaService: IAuditoriaService
{
    private readonly IAuditoriaRepositorio _auditoriaRepositorio;
    private readonly AuthenticationStateProvider _authStateProvider;
   
    public AuditoriaService(IRepositorioFactory fabrica, AuthenticationStateProvider authStateProvider)
    {
        _auditoriaRepositorio = fabrica.CrearAuditoriaRepositorio();
        _authStateProvider = authStateProvider;
    } 
    
    public async Task LogAccion(string accion, string detalles = "")
    {
        try
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
        
            var emailUsuarioLogueado = user?.FindFirst(ClaimTypes.Email)?.Value 
                                       ?? user?.FindFirst("email")?.Value
                                       ?? user?.Identity?.Name
                                       ?? "Sistema";

            var entry = new Auditoria(emailUsuarioLogueado, accion, detalles);
            await _auditoriaRepositorio.Log(entry);
        }
        catch (RepositorioException ex)
        {
            throw new AuditoriaException("Error al intentar guardar el registro de auditoría.", ex);
        }
        catch (Exception ex)
        {
            throw new AuditoriaException("Ocurrió un error inesperado al registrar la acción.", ex);
        }
      
    }

    public async Task<List<AuditoriaDto>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        try
        {
            var auditoriaEntries = await _auditoriaRepositorio.GetLogs(fechaDesde, fechaHasta);
        
        return auditoriaEntries.Select(AuditoriaDto.FromEntity).ToList();
        }
        catch (RepositorioException ex)
        {
            throw new AuditoriaException("Error al obtener los registros de auditoría.", ex);
        }
        catch (Exception ex)
        {
            throw new AuditoriaException("Ocurrió un error inesperado al consultar los registros de auditoría.", ex);
        }
    }
}
 