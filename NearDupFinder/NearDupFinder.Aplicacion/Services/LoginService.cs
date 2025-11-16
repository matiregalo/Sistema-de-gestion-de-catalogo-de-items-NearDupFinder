
 
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using NearDupFinder.Interfaces.Dtos;
using  NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Dominio.Entidades;



namespace NearDupFinder.Aplicacion.Services;


public class AuthResult
{
    public UsuarioDto Usuario { get; set; }
    public ClaimsPrincipal Principal { get; set; }
    public AuthenticationProperties AuthProps { get; set; }
}

public class LoginService:ILoginService
{
    private readonly ISeguridadService _seguridadService; 
    public LoginService(ISeguridadService seguridadService)
    {
        _seguridadService = seguridadService;
    }

    public async Task<ResultadoAutenticacion> Autenticar(string email, string password)
    {
        var usuario = await _seguridadService.Autenticar(email, password);

        if (usuario is null)
        {
            return null; 
        }
        
        var usuarioDto=new UsuarioDto();
        usuarioDto = UsuarioDto.FromEntity(usuario);
        
        
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, usuarioDto.Nombre),
            new Claim(ClaimTypes.Email, usuarioDto.Email),
            new Claim(ClaimTypes.NameIdentifier, usuarioDto.Id.ToString()), 
        };
        claims.AddRange(usuarioDto.Roles.Select(rol => new Claim(ClaimTypes.Role, rol)));

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
   
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true, 
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60),
        };
        
        return new ResultadoAutenticacion
        {
            Usuario = usuarioDto,
            Principal = claimsPrincipal,
            AuthProps = authProperties
        }; 
    }
 
    public async Task<bool> LoginAsync(UsuarioDto usuario, HttpContext httpContext)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, usuario.Nombre),
            new(ClaimTypes.Email, usuario.Email)
        };
       
        claims.AddRange(usuario.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true, 
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        };

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties
        );

        return true;
    }

    public async Task LogoutAsync(HttpContext httpContext)
    {
        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

}