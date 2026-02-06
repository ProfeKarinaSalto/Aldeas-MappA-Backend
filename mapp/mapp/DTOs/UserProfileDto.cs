namespace mapp.DTOs;

/// <summary>
/// DTO para respuesta de perfil de usuario (sin datos sensibles)
/// </summary>
public class UserProfileDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    
    // Datos de perfil
    public string? Nombre { get; set; }
    public int? Dni { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? Telefono { get; set; }
    public string? DireccionResidencia { get; set; }
    public string? Alias { get; set; }
    public string? GeneroAutoPercibido { get; set; }
    public string? EstadoCivil { get; set; }
    public string? ObraSocial { get; set; }
    public string? Geolocalizacion { get; set; }
    public int? CreadoPor { get; set; }
    public bool? RequiereAprobacion { get; set; }
    public string? Espacio { get; set; }
    public string? TipoProfesional { get; set; }
    public bool? EsEfector { get; set; }
    public bool? EsETratante { get; set; }
    public bool? RegistroConUsmya { get; set; }
    public bool Aprobado { get; set; }
}
