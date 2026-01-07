 
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
 
using System.Security.Claims;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ILoginService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ILoginService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginModel model)
    {
        if (!ModelState.IsValid)
        {
            var errores = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            var mensajeDeError = string.Join(";", errores);
            var errorUrl = $"/login?MensajeError={Uri.EscapeDataString(mensajeDeError)}";
            return Redirect(errorUrl);
        }

        try
        {

            var usuario = await _authService.Autenticar(model.Email, model.Password);


            if (usuario is null)
            {
                var errorUrl = $"/login?MensajeError={Uri.EscapeDataString("Email o contraseña incorrectos.")}";
                return Redirect(errorUrl);
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                usuario.Principal,
                usuario.AuthProps
            );

            return LocalRedirect("/");
        }
        catch (Exception ex)
        {
            // Log detallado del error
            _logger.LogError(ex, "Error en login para email: {Email}. Error: {Message}, StackTrace: {StackTrace}, InnerException: {InnerException}", 
                model.Email, ex.Message, ex.StackTrace, ex.InnerException?.Message);
            
            Console.WriteLine($"=== ERROR EN LOGIN ===");
            Console.WriteLine($"Email: {model.Email}");
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            Console.WriteLine($"InnerException: {ex.InnerException?.Message}");
            
            var errorUrl =
                $"/login?MensajeError={Uri.EscapeDataString("Error de servicio. No se pudo conectar a la base de datos.")}";
            return Redirect(errorUrl);
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    
        // Eliminar solo la cookie de autenticación que existe
       // Response.Cookies.Delete(".AspNetCore.Cookies", new CookieOptions
        //{
        //    Path = "/"
       // });
        

       return Redirect("/login");
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
