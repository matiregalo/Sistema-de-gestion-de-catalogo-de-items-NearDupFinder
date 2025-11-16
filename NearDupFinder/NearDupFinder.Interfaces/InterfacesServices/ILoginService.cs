using Microsoft.AspNetCore.Http;
using NearDupFinder.Interfaces.Dtos;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface ILoginService
{
    Task<ResultadoAutenticacion> Autenticar(string email, string password);
    Task<bool> LoginAsync(UsuarioDto usuario, HttpContext httpContext);
    Task LogoutAsync(HttpContext httpContext);
}