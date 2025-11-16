using Microsoft.AspNetCore.Http;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Services;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface ILoginService
{
    Task<ResultadoAutenticacion> Autenticar(string email, string password);
    Task<bool> LoginAsync(UsuarioDto usuario, HttpContext httpContext);
    Task LogoutAsync(HttpContext httpContext);
}