using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

public class CreateAsistenciaDto
{
    [Required(ErrorMessage = "El ID de la actividad es requerido")]
    public int IdActividad { get; set; }

    [Required(ErrorMessage = "El ID del usuario es requerido")]
    public int IdUser { get; set; }

    [Required(ErrorMessage = "El estado es requerido")]
    public string Estado { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "La observación no puede exceder 1000 caracteres")]
    public string Observacion { get; set; } = string.Empty;
}

public class UpdateAsistenciaDto
{
    public int? IdActividad { get; set; }

    public int? IdUser { get; set; }

    public string? Estado { get; set; }

    [MaxLength(1000, ErrorMessage = "La observación no puede exceder 1000 caracteres")]
    public string? Observacion { get; set; }
}

public class AsistenciaResponseDto
{
    public int Id { get; set; }
    public int IdActividad { get; set; }
    public int IdUser { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
}
