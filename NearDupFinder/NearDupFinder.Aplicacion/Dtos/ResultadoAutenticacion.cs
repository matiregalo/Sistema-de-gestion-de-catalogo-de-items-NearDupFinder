using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace NearDupFinder.Aplicacion.Dtos;

public class ResultadoAutenticacion
{
    public UsuarioDto Usuario { get; set; } 
    public ClaimsPrincipal Principal { get; set; } 
    public AuthenticationProperties AuthProps { get; set; }
}