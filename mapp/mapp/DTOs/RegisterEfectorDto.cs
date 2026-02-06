using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para registro de Efector
/// </summary>
public class RegisterEfectorDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es requerido")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El espacio es requerido")]
    public string Espacio { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de profesional es requerido")]
    public string TipoProfesional { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida")]
    [StringLength(16, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 16 caracteres")]
    public string Password { get; set; } = string.Empty;

    public bool EsETratante { get; set; } = false;

    // Aprobado será false por defecto hasta que un admin lo apruebe
}
