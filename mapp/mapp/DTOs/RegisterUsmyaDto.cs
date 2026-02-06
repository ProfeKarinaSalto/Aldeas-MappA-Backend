using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para registro de usuario USMYA
/// </summary>
public class RegisterUsmyaDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El DNI es requerido")]
    public int Dni { get; set; }

    [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "El teléfono es requerido")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección de residencia es requerida")]
    public string DireccionResidencia { get; set; } = string.Empty;

    public string? Alias { get; set; }

    [Required(ErrorMessage = "El género autopercibido es requerido")]
    public string GeneroAutoPercibido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado civil es requerido")]
    public string EstadoCivil { get; set; } = string.Empty;

    public string? ObraSocial { get; set; }

    public string? Geolocalizacion { get; set; }

    [Required(ErrorMessage = "La contraseña es requerida")]
    [StringLength(16, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 16 caracteres")]
    public string Password { get; set; } = string.Empty;

    public int? CreadoPor { get; set; } // ID del usuario que crea este registro

    public bool RequiereAprobacion { get; set; } = false;

    // Email generado automáticamente o proporcionado
    public string? Email { get; set; }
}
