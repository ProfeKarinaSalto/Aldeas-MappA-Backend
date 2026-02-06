using System.ComponentModel.DataAnnotations;
using mapp.Entities.Enums;

namespace mapp.Entities;

public class UserEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public bool IsVerified { get; set; } = false;

    [Required]
    public UserRoleEnum Role { get; set; } = UserRoleEnum.DefaultUser;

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
    public bool Aprobado { get; set; } = false;
}