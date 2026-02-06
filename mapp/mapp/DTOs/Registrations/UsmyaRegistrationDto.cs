using System;
using System.ComponentModel.DataAnnotations;
using mapp.Validation.Attributes;

namespace mapp.DTOs.Registrations;

public class UsmyaRegistrationDto
{
    [Required]
    [MaxLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [ArgentinaDni]
    public string Dni { get; set; } = string.Empty;

    [Required]
    [ArgentinaPhone]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    public DateTime FechaNacimiento { get; set; }
}
