using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

/// <summary>
/// DTO para crear una nueva relación EfectorUsmya
/// </summary>
public class CreateEfectorUsmyaDto
{
    [Required(ErrorMessage = "El ID de Efector es requerido")]
    public int IdEfector { get; set; }

    [Required(ErrorMessage = "El ID de Usmya es requerido")]
    public int IdUsmya { get; set; }
}

/// <summary>
/// DTO de respuesta para EfectorUsmya
/// </summary>
public class EfectorUsmyaResponseDto
{
    public int Id { get; set; }
    public int IdEfector { get; set; }
    public int IdUsmya { get; set; }
}

/// <summary>
/// DTO mínimo para la entidad Usmya (usado en el endpoint getUsmyaUsersByEfectorId)
/// </summary>
public class UsmyaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Dni { get; set; }
    public string? Telefono { get; set; }
}
