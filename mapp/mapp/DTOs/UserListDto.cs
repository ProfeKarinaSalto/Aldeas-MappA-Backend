namespace mapp.DTOs;

/// <summary>
/// DTO para listado de usuarios (con Role como string)
/// </summary>
public class UserListDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Como string (ej: "admin", "agente")
    public bool IsVerified { get; set; }
    public bool Aprobado { get; set; }
    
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
}
