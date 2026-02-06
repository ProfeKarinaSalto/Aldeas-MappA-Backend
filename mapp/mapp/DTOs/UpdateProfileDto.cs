using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para actualización de perfil según rol del usuario
/// </summary>
public class UpdateProfileDto
{
    // Campos básicos (default_user)
    public string? Nombre { get; set; }
    public string? Telefono { get; set; }
    public string? Alias { get; set; }
    
    // Campos personales (default_user y roles superiores)
    public int? Dni { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? DireccionResidencia { get; set; }
    public string? GeneroAutoPercibido { get; set; }
    public string? EstadoCivil { get; set; }
    public string? ObraSocial { get; set; }
    
    // Campos de geolocalización (agente, referente, efector, usmya, admin)
    public string? Geolocalizacion { get; set; }
    
    // Campos de gestión (agente, referente, efector, usmya, admin)
    public string? Espacio { get; set; }
    public string? TipoProfesional { get; set; }
    
    // Campos institucionales (efector, usmya, admin)
    public bool? EsEfector { get; set; }
    public bool? EsETratante { get; set; }
    
    // Campos administrativos (admin)
    public int? CreadoPor { get; set; }
    public bool? RequiereAprobacion { get; set; }
}
