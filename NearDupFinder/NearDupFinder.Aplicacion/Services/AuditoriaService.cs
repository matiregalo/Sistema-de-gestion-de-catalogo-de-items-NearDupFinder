using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Aplicacion.Services;

 
public class AuditoriaService: IAuditoriaService
{
    private readonly IAuditoriaRepository _auditoriaRepository;
    private readonly AuthenticationStateProvider _authStateProvider;
   
    public AuditoriaService(IAuditoriaRepository auditoriaRepository, AuthenticationStateProvider authStateProvider)
    {
        _auditoriaRepository = auditoriaRepository;
        _authStateProvider = authStateProvider;
    }

    public async Task LogAccion(string accion, string detalles = "")
    {
        var authState = await _authStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;
        
        var emailUsuarioLogueado = user?.FindFirst(ClaimTypes.Email)?.Value 
                                   ?? user?.FindFirst("email")?.Value
                                   ?? user?.Identity?.Name
                                   ?? "Sistema";

        var entry = new AuditoriaEntry(emailUsuarioLogueado, accion, detalles);
        await _auditoriaRepository.Log(entry);
    }

    public async Task<List<AuditoriaDto>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        var auditoriaEntries = await _auditoriaRepository.GetLogs(fechaDesde, fechaHasta);
        
        return auditoriaEntries.Select(AuditoriaDto.FromEntity).ToList();
    }
}
 