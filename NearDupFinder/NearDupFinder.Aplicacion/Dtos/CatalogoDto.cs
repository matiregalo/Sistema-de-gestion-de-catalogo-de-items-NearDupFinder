using System.ComponentModel.DataAnnotations;

namespace NearDupFinder.Aplicacion.Dtos;

public record CrearCatalogoDto(string Titulo, string? Descripcion);
public record ActualizarCatalogoDto(string Titulo, string? Descripcion);
public class CatalogoFormDto
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(120, MinimumLength = 1, 
        ErrorMessage = "El título debe tener entre 1 y 120 caracteres")]
    public string Titulo { get; set; } = "";

    [StringLength(400, ErrorMessage = "La descripción no puede exceder 400 caracteres")]
    public string? Descripcion { get; set; }
}

//public class CatalogoDto
//{
//    
//}